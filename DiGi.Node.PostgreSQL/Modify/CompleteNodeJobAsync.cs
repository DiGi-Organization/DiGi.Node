using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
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

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(resultJson);
                using JsonDocument? jsonDocument_Activity = activityJson is null ? null : JsonDocument.Parse(activityJson);
            }
            catch (JsonException)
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

            if (nodeJob.Status == NodeJobStatus.Succeeded && nodeJob.ClaimId == claimId)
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

            string commandText = $@"
                UPDATE {Constants.TableName.Job} SET
                    status = 10, reason = 0, claim_id = @claim_id, claimed_node_id = @node_id, result = @result, activity_summary = COALESCE(@activity, activity_summary),
                    finished_at = now(), finished_late = @finished_late, interrupted_at = NULL, job_token_hash = NULL,
                    delivery_token_hash = NULL, delivery_token_claim_id = NULL, delivery_token_expires_at = NULL
                WHERE id = @id;

                UPDATE {Constants.TableName.JobClaim} SET ended_at = now(), end_status = 12, reason = @completed_elsewhere
                WHERE job_id = @id AND id <> @claim_id AND ended_at IS NULL;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("result", NpgsqlDbType.Jsonb) { Value = resultJson });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("activity", NpgsqlDbType.Jsonb) { Value = (object?)activityJson ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("finished_late", NpgsqlDbType.Boolean) { Value = isLate });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("completed_elsewhere", NpgsqlDbType.Smallint) { Value = (short)NodeJobReason.CompletedElsewhere });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Succeeded, NodeJobReason.Undefined, nodeJobMeasures, commandTimeout, cancellationToken);
            await npgsqlConnection.InsertNodeJobEventAsync([jobId], isLate ? NodeEventType.JobFinishedLate : NodeEventType.JobSucceeded, NodeEventSeverity.Notice, NodeEventActor.Node, commandTimeout, cancellationToken);

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
