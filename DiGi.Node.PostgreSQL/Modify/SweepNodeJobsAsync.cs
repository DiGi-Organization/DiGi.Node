using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Ends what time has ended (05 §4): claims whose lease ran out, resume windows, unanswered requests, jobs whose package or machine is gone, and jobs that waited too long.
        /// <para>Each step takes at most one batch of rows and skips rows another transaction holds, so call it again while <see cref="NodeSweepResult.HasMore"/>. Each change writes its claim history and event in the same transaction. In the startup grace no lease and no window ends. When the settings cannot be read, nothing that depends on a period is ended. Each job that expires is logged as an error.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="userIds">The accounts whose jobs are swept, or null for all.</param>
        /// <param name="nodeStartupGrace">The grace after a start of the server, or null for none.</param>
        /// <param name="batchSize">The most rows one step takes.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the pass changed, or null without a connection.</returns>
        public static async Task<NodeSweepResult?> SweepNodeJobsAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<int>? userIds, NodeStartupGrace? nodeStartupGrace, int batchSize = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            int[]? ids = userIds?.ToArray();
            bool isGrace = nodeStartupGrace?.IsActive == true;

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(null, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            bool? isStopped = await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken);

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            string condition = $"(@user_ids IS NULL OR user_id = ANY (@user_ids))";

            // 1. The lease ran out.
            List<(Guid Id, short Status, short Reason)> rows_Lease = [];
            if (!isGrace)
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.Job} SET
                        status = CASE WHEN status <> 4 THEN 5 WHEN reason = 16 THEN 1 ELSE 12 END,
                        reason = CASE WHEN status = 4 THEN reason ELSE 5 END,
                        interrupted_at = CASE WHEN status = 4 THEN NULL ELSE now() END,
                        finished_at = CASE WHEN status = 4 AND reason <> 16 THEN now() ELSE NULL END,
                        handed_back_at = CASE WHEN status = 4 AND reason = 16 THEN now() ELSE handed_back_at END,
                        handed_back_node_id = CASE WHEN status = 4 AND reason = 16 THEN claimed_node_id ELSE handed_back_node_id END,
                        attempts = CASE WHEN status = 4 AND reason = 16 THEN GREATEST(attempts - 1, 0) ELSE attempts END,
                        job_token_hash = NULL
                    WHERE id IN (SELECT id FROM {Constants.TableName.Job}
                                 WHERE status IN (2, 3, 4) AND claimed_at < now() - @lease AND {condition}
                                 ORDER BY claimed_at LIMIT @batch_size FOR UPDATE SKIP LOCKED)
                    RETURNING id, status, reason;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("lease", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.Lease });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    rows_Lease.Add((npgsqlDataReader.GetGuid(0), npgsqlDataReader.GetInt16(1), npgsqlDataReader.GetInt16(2)));
                }
            }

            // 2. The resume window or limit ended: back to the queue, or expired.
            List<(Guid Id, short Status, short Reason)> rows_Window = [];
            if (!isGrace && nodeSettingResults is not null)
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.Job} j SET
                        status = CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN 1 ELSE 13 END,
                        finished_at = CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN NULL ELSE now() END
                    FROM {Constants.TableName.Package} p
                    WHERE p.id = j.package_id AND j.id IN (
                        SELECT w.id FROM {Constants.TableName.Job} w
                        JOIN {Constants.TableName.Package} q ON q.id = w.package_id
                        WHERE w.status = 5 AND w.interrupted_at < now() - CASE WHEN q.idempotent AND w.attempts < q.max_attempts THEN @resume_window ELSE @resume_limit END
                          AND (@user_ids IS NULL OR w.user_id = ANY (@user_ids))
                        ORDER BY w.interrupted_at LIMIT @batch_size FOR UPDATE OF w SKIP LOCKED)
                    RETURNING j.id, j.status, j.reason;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("resume_window", NpgsqlDbType.Interval) { Value = TimeSpan.FromMinutes(nodeSettingResults.First(x => x.Key == "jobs.resumeWindowMinutes").Value) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("resume_limit", NpgsqlDbType.Interval) { Value = TimeSpan.FromHours(nodeSettingResults.First(x => x.Key == "jobs.resumeLimitHours").Value) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    rows_Window.Add((npgsqlDataReader.GetGuid(0), npgsqlDataReader.GetInt16(1), npgsqlDataReader.GetInt16(2)));
                }
            }

            // 3. A model's request nobody answered in the time its user gives.
            List<Guid> ids_Approval = [];
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.Job} SET status = 12, reason = 18, finished_at = now()
                    WHERE id IN (SELECT id FROM {Constants.TableName.Job}
                                 WHERE status = 6 AND {DiGi.Node.PostgreSQL.Query.NodeApprovalExpiredCondition($"{Constants.TableName.Job}.user_id", $"{Constants.TableName.Job}.created_at")} AND {condition}
                                 ORDER BY created_at LIMIT @batch_size FOR UPDATE SKIP LOCKED)
                    RETURNING id;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    ids_Approval.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            // 4. What it waits for will not come: the package is withdrawn or the named machine is gone. A job its machine may still take back waits for that first.
            List<Guid> ids_Unrunnable = [];
            if (nodeSettingResults is not null)
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.Job} j SET status = 12, finished_at = now(), reason = CASE WHEN p.disabled_at IS NOT NULL THEN 21 ELSE 4 END
                    FROM {Constants.TableName.Package} p
                    WHERE p.id = j.package_id AND j.id IN (
                        SELECT w.id FROM {Constants.TableName.Job} w
                        JOIN {Constants.TableName.Package} q ON q.id = w.package_id
                        WHERE w.status IN (1, 6)
                          AND (w.interrupted_at IS NULL OR w.interrupted_at < now() - @resume_limit)
                          AND (q.disabled_at IS NOT NULL OR (w.target = 1 AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Node} n WHERE n.id = w.node_id AND n.revoked_at IS NULL)))
                          AND (@user_ids IS NULL OR w.user_id = ANY (@user_ids))
                        ORDER BY w.created_at LIMIT @batch_size FOR UPDATE OF w SKIP LOCKED)
                    RETURNING j.id;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("resume_limit", NpgsqlDbType.Interval) { Value = TimeSpan.FromHours(nodeSettingResults.First(x => x.Key == "jobs.resumeLimitHours").Value) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    ids_Unrunnable.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            // 5. A job that waited too long for a machine. Not while the service is stopped, as nothing could take it.
            List<Guid> ids_Waiting = [];
            if (nodeSettingResults is not null && isStopped == false)
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.Job} SET status = 13, reason = 29, finished_at = now()
                    WHERE id IN (SELECT id FROM {Constants.TableName.Job}
                                 WHERE status = 1 AND workflow_id IS NULL AND GREATEST(created_at, interrupted_at, handed_back_at) < now() - @waiting AND {condition}
                                 ORDER BY created_at LIMIT @batch_size FOR UPDATE SKIP LOCKED)
                    RETURNING id;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("waiting", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(nodeSettingResults.First(x => x.Key == "jobs.waitingDays").Value) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    ids_Waiting.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            // The history row of each claim that ended here takes the job's new status and reason.
            Guid[] ids_Claim = rows_Lease.Concat(rows_Window).Select(x => x.Id).ToArray();
            foreach (Guid[] ids_Batch in ids_Claim.Chunk(1000))
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.JobClaim} c SET ended_at = COALESCE(c.ended_at, now()), end_status = j.status, reason = j.reason
                    FROM {Constants.TableName.Job} j
                    WHERE j.id = ANY (@ids) AND c.id = j.claim_id;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = ids_Batch });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<(IEnumerable<Guid> Ids, NodeEventType NodeEventType, NodeEventSeverity NodeEventSeverity)> events =
            [
                (rows_Lease.Where(x => x.Status == (short)NodeJobStatus.Interrupted).Select(x => x.Id), NodeEventType.JobInterrupted, NodeEventSeverity.Warning),
                (rows_Lease.Where(x => x.Status == (short)NodeJobStatus.Queued).Select(x => x.Id), NodeEventType.JobHandedBack, NodeEventSeverity.Notice),
                (rows_Lease.Where(x => x.Status == (short)NodeJobStatus.Canceled).Select(x => x.Id).Concat(ids_Approval).Concat(ids_Unrunnable), NodeEventType.JobCanceled, NodeEventSeverity.Warning),
                (rows_Window.Where(x => x.Status == (short)NodeJobStatus.Expired).Select(x => x.Id).Concat(ids_Waiting), NodeEventType.JobExpired, NodeEventSeverity.Warning),
            ];

            foreach ((IEnumerable<Guid> ids_Event, NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity) in events)
            {
                await npgsqlConnection.InsertNodeJobEventAsync(ids_Event, nodeEventType, nodeEventSeverity, NodeEventActor.System, commandTimeout, cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            foreach (Guid id in rows_Window.Where(x => x.Status == (short)NodeJobStatus.Expired).Select(x => x.Id).Concat(ids_Waiting))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: job {JobId} expired", nameof(SweepNodeJobsAsync), id);
            }

            bool hasMore = rows_Lease.Count == batchSize || rows_Window.Count == batchSize || ids_Approval.Count == batchSize || ids_Unrunnable.Count == batchSize || ids_Waiting.Count == batchSize;

            return new NodeSweepResult(rows_Lease.Count, rows_Window.Count, ids_Approval.Count, ids_Unrunnable.Count, ids_Waiting.Count, hasMore);
        }
    }
}
