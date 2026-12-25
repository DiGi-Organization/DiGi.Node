using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Marks a job as failed, with the type and message of its error.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobReason">Why it failed, such as a crash or a time limit, or Undefined for an error of the script.</param>
        /// <param name="errorType">The type of the error, or null.</param>
        /// <param name="errorMessage">The message, at most 4,000 characters are kept, or null.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> FailNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            NodeJobReason nodeJobReason,
            string? errorType,
            string? errorMessage,
            string? activityJson,
            NodeJobMeasures? nodeJobMeasures,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            if (activityJson is not null && !activityJson.IsPostgreSQLJson())
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            NodeJob? nodeJob = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            if (nodeJob is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
            }

            if (nodeJob.ClaimedNodeId != nodeId || nodeJob.ClaimId != claimId)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            // A report sent twice: the job is failed, or was queued again for more memory and no machine has taken it since.
            if (nodeJob.Status == NodeJobStatus.Failed || (nodeJob.Status == NodeJobStatus.Queued && nodeJobReason == NodeJobReason.MemoryLimit && nodeJob.Reason == NodeJobReason.MemoryLimit))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Repeated, nodeJob);
            }

            if (nodeJob.Status is not (NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested or NodeJobStatus.Interrupted))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            string? message = errorMessage.PostgreSQLText(4000);

            if (nodeJobReason == NodeJobReason.MemoryLimit && nodeJob.Status != NodeJobStatus.CancelRequested && await npgsqlConnection.RaiseNodeJobMemoryLimitAsync(jobId, commandTimeout, cancellationToken))
            {
                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Failed, nodeJobReason, nodeJobMeasures, commandTimeout, cancellationToken);

                NodeJob? nodeJob_Queued = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
                await npgsqlTransaction.CommitAsync(cancellationToken);
                return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Queued);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = 11, reason = @reason, error_type = @error_type, error_message = @error_message, activity_summary = COALESCE(@activity, activity_summary), finished_at = now(), interrupted_at = NULL, job_token_hash = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("error_type", NpgsqlDbType.Text) { Value = (object?)errorType.PostgreSQLText() ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("error_message", NpgsqlDbType.Text) { Value = (object?)message ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("activity", NpgsqlDbType.Jsonb) { Value = (object?)activityJson ?? DBNull.Value });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Failed, nodeJobReason, nodeJobMeasures, commandTimeout, cancellationToken);
            await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobFailed, NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
