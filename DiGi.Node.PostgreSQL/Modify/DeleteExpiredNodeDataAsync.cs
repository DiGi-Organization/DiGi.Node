using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes what is older than its retention period (05 §5). Run it once a day.
        /// <para>Finished jobs go after the <c>retention.jobDays</c> of their account, and their creators are told seven days before. Events go after <c>retention.eventDays</c>, except unresolved decisions and unread security events. Revoked machines and grants go after 30 days; expired sessions, finished pairings and withdrawn scripts no job uses go at once. Operator alarms go 90 days after they are over. When the settings cannot be read, nothing is deleted, and a value outside its range counts as the nearest end of the range.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What was deleted, or null when the settings could not be read.</returns>
        public static async Task<NodeRetentionResult?> DeleteExpiredNodeDataAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(null, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return null;
            }

            // Accounts with their own period; everybody else takes the platform's.
            List<int> userIds = [];
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT DISTINCT user_id FROM {Constants.TableName.Setting} WHERE key = 'retention.jobDays' AND user_id IS NOT NULL;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    userIds.Add(npgsqlDataReader.GetInt32(0));
                }
            }

            List<(int? UserId, long Days)> periods = [];
            NodeSettingResult nodeSettingResult_Platform = nodeSettingResults.First(x => x.Key == "retention.jobDays");
            periods.Add((null, nodeSettingResult_Platform.Value));

            foreach (int userId in userIds)
            {
                NodeSettingResult? nodeSettingResult = (await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken))?.First(x => x.Key == "retention.jobDays");
                if (nodeSettingResult is not null)
                {
                    periods.Add((userId, nodeSettingResult.Value));
                }
            }

            int jobCount = 0;
            int noticeCount = 0;
            int workflowCount = 0;

            // A pinned output keeps the record it came from (D95), but not its log.
            string pinned = $"SELECT 1 FROM {Constants.TableName.ArtifactReference} r WHERE r.pinned AND r.owner_user_id";
            string pinned_Job = $"EXISTS ({pinned} = j.user_id AND r.sha256 = ANY (j.output_artifacts))";
            foreach ((int? userId, long days) in periods)
            {
                string condition = userId is null ? "NOT (j.user_id = ANY (@user_ids))" : "j.user_id = @user_id";

                List<Guid> ids_Notice = [];
                string commandText_Notice = $@"
                    SELECT j.id FROM {Constants.TableName.Job} j
                    WHERE j.status >= 10 AND j.workflow_id IS NULL AND {condition}
                      AND j.finished_at < now() - @notice_age AND j.finished_at >= now() - @age
                      AND NOT {pinned_Job}
                      AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Event} e WHERE e.job_id = j.id AND e.type = 15);";

                await using (NpgsqlCommand npgsqlCommand = new(commandText_Notice, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds.ToArray() });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId ?? 0 });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(days) });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("notice_age", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(Math.Max(0, days - 7)) });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        ids_Notice.Add(npgsqlDataReader.GetGuid(0));
                    }
                }

                noticeCount += await npgsqlConnection.InsertNodeJobEventAsync(ids_Notice, NodeEventType.JobDeletionUpcoming, NodeEventSeverity.Info, NodeEventActor.System, commandTimeout, cancellationToken);

                // A workflow goes as a whole: its jobs have no use without it, and it none without them.
                string condition_Workflow = userId is null ? "NOT (w.owner_user_id = ANY (@user_ids))" : "w.owner_user_id = @user_id";
                string commandText_Job = $"DELETE FROM {Constants.TableName.Job} j WHERE j.status >= 10 AND j.workflow_id IS NULL AND j.finished_at < now() - @age AND {condition} AND NOT {pinned_Job};";
                string commandText_Workflow = $@"
                    WITH ended AS (
                        SELECT w.id FROM {Constants.TableName.Workflow} w
                        WHERE w.status >= 10 AND w.finished_at < now() - @age AND {condition_Workflow}
                          AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.workflow_id = w.id AND (j.status < 10 OR {pinned_Job}))
                          AND NOT EXISTS ({pinned} = w.owner_user_id AND r.workflow_id = w.id)
                          AND NOT EXISTS (
                            {pinned} = w.owner_user_id AND r.sha256 IN (
                                SELECT jsonb_array_elements_text(o.value) FROM {Constants.TableName.WorkflowStep} s CROSS JOIN LATERAL jsonb_each(s.outputs) o WHERE s.workflow_id = w.id))
                        FOR UPDATE),
                    jobs AS (DELETE FROM {Constants.TableName.Job} j USING ended e WHERE j.workflow_id = e.id)
                    DELETE FROM {Constants.TableName.Workflow} w USING ended e WHERE w.id = e.id;";
                string commandText_Log = $"DELETE FROM {Constants.TableName.JobLog} l USING {Constants.TableName.Job} j WHERE j.id = l.job_id AND j.status >= 10 AND j.finished_at < now() - @age AND {condition};";

                foreach (string commandText in new[] { commandText_Job, commandText_Workflow, commandText_Log })
                {
                    await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds.ToArray() });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId ?? 0 });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(days) });
                    int count = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                    jobCount += commandText == commandText_Job ? count : 0;
                    workflowCount += commandText == commandText_Workflow ? count : 0;
                }
            }

            NodeSettingResult nodeSettingResult_Event = nodeSettingResults.First(x => x.Key == "retention.eventDays");

            string commandText_Event = $"DELETE FROM {Constants.TableName.Event} WHERE created_at < now() - @age AND NOT (severity = 4 AND resolved_at IS NULL) AND NOT (severity = 5 AND read_at IS NULL);";
            string commandText_Access = $"DELETE FROM {Constants.TableName.NodeAccess} WHERE revoked_at < now() - interval '30 days' OR (accepted_at IS NULL AND invitation_expires_at < now() - interval '30 days');";
            string commandText_Node = $"DELETE FROM {Constants.TableName.Node} WHERE revoked_at < now() - interval '30 days';";
            string commandText_Session = $"DELETE FROM {Constants.TableName.NodeSession} WHERE expires_at < now();";
            // The expiry ends a pairing nobody approved. An approved one waits for its tray to poll: it goes two minutes
            // after the first answer, at the first session, or with its machine (04 §2.1 rule 4).
            string commandText_Pairing = $"DELETE FROM {Constants.TableName.Pairing} p WHERE (p.node_id IS NULL AND p.expires_at < now()) OR p.token_issued_at < now() - interval '2 minutes' OR (p.node_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Node} n WHERE n.id = p.node_id AND n.revoked_at IS NULL));";

            string commandText_Alarm = $"DELETE FROM {Constants.TableName.Alarm} WHERE over_at < now() - interval '90 days';";

            int[] counts = new int[6];
            string[] commandTexts = [commandText_Event, commandText_Access, commandText_Node, commandText_Session, commandText_Pairing, commandText_Alarm];
            for (int i = 0; i < commandTexts.Length; i++)
            {
                await using NpgsqlCommand npgsqlCommand = new(commandTexts[i], npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(nodeSettingResult_Event.Value) });
                counts[i] = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<string?> contentPaths = [];
            string commandText_Package = $@"
                DELETE FROM {Constants.TableName.Package} p
                WHERE p.owner_user_id IS NOT NULL AND p.disabled_at IS NOT NULL AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.package_id = p.id)
                RETURNING content_path;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Package, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    contentPaths.Add(npgsqlDataReader.IsDBNull(0) ? null : npgsqlDataReader.GetString(0));
                }
            }

            // A setup of a script that has no version left goes with the script (25 §6). A system script is never deleted here.
            string commandText_RunSetup = $@"
                DELETE FROM {Constants.TableName.RunSetup} s
                WHERE s.package_name IS NOT NULL AND s.trust = {(int)PackageTrust.User}
                    AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Package} p WHERE p.owner_user_id = s.user_id AND p.name = s.package_name);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_RunSetup, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (string? contentPath in contentPaths)
            {
                if (contentPath is null)
                {
                    continue;
                }

                try
                {
                    File.Delete(contentPath);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Serilog.Modify.Log(exception, "{Method}: the package file {ContentPath} was not deleted", nameof(DeleteExpiredNodeDataAsync), contentPath);
                }
            }

            return new NodeRetentionResult(jobCount, noticeCount, counts[0], counts[2], counts[1], contentPaths.Count, counts[3], counts[4], counts[5], workflowCount);
        }
    }
}
