using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores the result of a job and marks it succeeded (16 §6.1).
        /// <para>A result is accepted from any claim of the job while the job is not terminal, and for seven days after it expired, which is marked as finished late. A repeated call of the same claim changes nothing. A canceled or failed job, and one that another claim finished, refuses it; the creator is told once that a result was not used.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that made the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="resultJson">The result, JSON of at most 1 MiB.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="nodeJobMapReader">Reads the map file of a job whose package declares a map and answers with its number of rows, or with the rule it breaks (25 §5.2). Without it such a job fails.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> CompleteNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            string? resultJson,
            string? activityJson,
            NodeJobMeasures? nodeJobMeasures,
            Func<NodeJobMap, CancellationToken, Task<(int RowCount, string? Message)>>? nodeJobMapReader = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            if (resultJson is null || Encoding.UTF8.GetByteCount(resultJson) > 1024 * 1024)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Invalid);
            }

            if (!resultJson.IsPostgreSQLJson() || (activityJson is not null && !activityJson.IsPostgreSQLJson()))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock_shared(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            NodeJob? nodeJob = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            if (nodeJob is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
            }

            string commandText_Claim = $@"
                SELECT c.reason, j.finished_at >= now() - @late_result
                FROM {Constants.TableName.JobClaim} c
                JOIN {Constants.TableName.Job} j ON j.id = c.job_id
                WHERE c.id = @claim_id AND c.job_id = @id AND c.node_id = @node_id;";

            short? claimReason;
            bool isRecent;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Claim, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("late_result", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.LateResult });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
                }

                claimReason = npgsqlDataReader.IsDBNull(0) ? null : npgsqlDataReader.GetInt16(0);
                isRecent = !npgsqlDataReader.IsDBNull(1) && npgsqlDataReader.GetBoolean(1);
            }

            if ((nodeJob.Status == NodeJobStatus.Succeeded || (nodeJob.Status == NodeJobStatus.Failed && nodeJob.Reason == NodeJobReason.OutputMismatch)) && nodeJob.ClaimId == claimId)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Repeated, nodeJob);
            }

            bool isLate = nodeJob.Status == NodeJobStatus.Expired && isRecent;
            bool isAccepted = isLate || nodeJob.Status is NodeJobStatus.Queued or NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested or NodeJobStatus.Interrupted;

            // A job the operator stopped takes no result, whatever its status.
            if (!isAccepted || claimReason == (short)NodeJobReason.StoppedByOperator)
            {
                await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.Event} WHERE job_id = @id AND type = @type);", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)NodeEventType.JobResultUnused });

                    if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true)
                    {
                        return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
                    }
                }

                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobResultUnused, NodeEventSeverity.Notice, NodeEventActor.Node, commandTimeout, cancellationToken);
                await npgsqlTransaction.CommitAsync(cancellationToken);
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            // A step that left out an output, or gave two where one belongs, did not do its work, whatever its result says (18 §3.1).
            (Dictionary<string, List<string>>? outputs, string? message) = await npgsqlConnection.NodeJobOutputsAsync(jobId, claimId, commandTimeout, cancellationToken);
            // A map the server cannot read by its rules fails the output like a missing one.
            int? mapRows = null;
            if (message is null && await npgsqlConnection.NodeJobMapAsync(jobId, outputs, commandTimeout, cancellationToken) is NodeJobMap nodeJobMap)
            {
                (int rowCount, message) = nodeJobMapReader is null ? (0, "The server could not read the map file.") : await nodeJobMapReader(nodeJobMap, cancellationToken);
                if (message is null)
                {
                    // The jobs of one workflow are counted one after another, so two of them cannot pass the limit together.
                    await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
                    {
                        npgsqlCommand.CommandTimeout = commandTimeout;
                        npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = string.Concat(Constants.AdvisoryLockName.MapRows, nodeJobMap.WorkflowId.ToString("N")) });
                        await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                    }

                    await using NpgsqlCommand npgsqlCommand_Sum = new($"SELECT COALESCE(sum(map_rows), 0) FROM {Constants.TableName.Job} WHERE workflow_id = @workflow_id AND id <> @id;", npgsqlConnection, npgsqlTransaction);
                    npgsqlCommand_Sum.CommandTimeout = commandTimeout;
                    npgsqlCommand_Sum.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = nodeJobMap.WorkflowId });
                    npgsqlCommand_Sum.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });

                    if (await npgsqlCommand_Sum.ExecuteScalarAsync(cancellationToken) is long count && count + rowCount > DiGi.Node.Constants.Limit.MapRows)
                    {
                        message = $"The map files of the workflow would have more than {DiGi.Node.Constants.Limit.MapRows} rows.";
                    }
                    else
                    {
                        mapRows = rowCount;
                    }
                }
            }

            NodeJobStatus nodeJobStatus = message is null ? NodeJobStatus.Succeeded : NodeJobStatus.Failed;
            NodeJobReason nodeJobReason = message is null ? NodeJobReason.Undefined : NodeJobReason.OutputMismatch;

            string commandText = $@"
                UPDATE {Constants.TableName.Job} SET
                    status = @status, reason = @reason, claim_id = @claim_id, claimed_node_id = @node_id, result = @result, activity_summary = COALESCE(@activity, activity_summary),
                    outputs = @outputs, output_artifacts = @output_artifacts, error_message = COALESCE(@error_message, error_message),
                    finished_at = now(), finished_late = @finished_late, interrupted_at = NULL, job_token_hash = NULL,
                    delivery_token_hash = NULL, delivery_token_claim_id = NULL, delivery_token_expires_at = NULL,
                    map_rows = @map_rows, map_serial = NULL
                WHERE id = @id;

                UPDATE {Constants.TableName.JobClaim} SET ended_at = now(), end_status = 12, reason = @completed_elsewhere
                WHERE job_id = @id AND id <> @claim_id AND ended_at IS NULL;

                -- What a running workflow uses is kept until it ends.
                UPDATE {Constants.TableName.ArtifactReference} r SET expires_at = NULL
                FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Workflow} w ON w.id = j.workflow_id AND w.status < 10
                WHERE j.id = @id AND r.owner_user_id = j.user_id AND r.sha256 = ANY (@output_artifacts);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("result", NpgsqlDbType.Jsonb) { Value = resultJson });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("activity", NpgsqlDbType.Jsonb) { Value = (object?)activityJson ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("finished_late", NpgsqlDbType.Boolean) { Value = isLate });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)nodeJobStatus });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("error_message", NpgsqlDbType.Text) { Value = (object?)message ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("outputs", NpgsqlDbType.Jsonb) { Value = outputs is null ? DBNull.Value : JsonSerializer.Serialize(outputs) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("output_artifacts", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = outputs is null ? DBNull.Value : outputs.Values.SelectMany(x => x).Distinct(StringComparer.Ordinal).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("completed_elsewhere", NpgsqlDbType.Smallint) { Value = (short)NodeJobReason.CompletedElsewhere });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("map_rows", NpgsqlDbType.Integer) { Value = (object?)mapRows ?? DBNull.Value });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, nodeJobStatus, nodeJobReason, nodeJobMeasures, commandTimeout, cancellationToken);
            await npgsqlConnection.InsertNodeJobEventAsync([jobId], message is not null ? NodeEventType.JobFailed : isLate ? NodeEventType.JobFinishedLate : NodeEventType.JobSucceeded, message is null ? NodeEventSeverity.Notice : NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
