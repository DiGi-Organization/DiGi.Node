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
        /// Records that a machine gives up a job for now or for good: at a shutdown, sleep, exit or update, or to hand it back (16 §3, §6.3).
        /// <para>The job becomes interrupted at once, so its resume window starts without waiting for the lease. A job that may not run again and whose worker is gone expires at once. A hand-back returns a job that may run again to the queue without counting the attempt; a cancel in progress wins.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobReason">Why the machine gives it up.</param>
        /// <param name="workerAlive">True when the worker still exists and can go on.</param>
        /// <param name="nodeJobMeasures">What the job used so far, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> AbandonNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            NodeJobReason nodeJobReason,
            bool workerAlive,
            NodeJobMeasures? nodeJobMeasures,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            if (nodeJobReason == NodeJobReason.Undefined)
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

            bool isIdempotent;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT idempotent FROM {Constants.TableName.Package} WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeJob.PackageId });
                isIdempotent = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }

            bool isExpired = !workerAlive && !isIdempotent;
            bool isLeased = nodeJob.Status is NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested;
            if (!isLeased && !(nodeJob.Status == NodeJobStatus.Interrupted && isExpired))
            {
                NodeTransitionOutcome nodeTransitionOutcome = nodeJob.Status is NodeJobStatus.Interrupted or NodeJobStatus.Expired or NodeJobStatus.Canceled || (nodeJob.Status == NodeJobStatus.Queued && nodeJob.Reason == NodeJobReason.HandedBack)
                    ? NodeTransitionOutcome.Repeated
                    : NodeTransitionOutcome.Conflict;
                return new NodeTransitionResult(nodeTransitionOutcome, nodeJob);
            }

            bool isHandBack = nodeJobReason == NodeJobReason.HandedBack || (nodeJob.Status == NodeJobStatus.CancelRequested && nodeJob.Reason == NodeJobReason.HandedBack);
            if (nodeJob.Status == NodeJobStatus.CancelRequested && nodeJob.Reason != NodeJobReason.HandedBack)
            {
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = 12, finished_at = now(), job_token_hash = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Canceled, nodeJob.Reason, nodeJobMeasures, commandTimeout, cancellationToken);
                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobCanceled, nodeJob.Reason == NodeJobReason.User ? NodeEventSeverity.Notice : NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);
            }
            else if (isHandBack)
            {
                if (!isIdempotent)
                {
                    return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
                }

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = 1, reason = @reason, attempts = GREATEST(attempts - 1, 0), handed_back_at = now(), handed_back_node_id = @node_id, interrupted_at = NULL, job_token_hash = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)NodeJobReason.HandedBack });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Queued, NodeJobReason.HandedBack, nodeJobMeasures, commandTimeout, cancellationToken);
                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobHandedBack, NodeEventSeverity.Notice, NodeEventActor.Node, commandTimeout, cancellationToken);
            }
            else
            {
                NodeJobStatus nodeJobStatus = isExpired ? NodeJobStatus.Expired : NodeJobStatus.Interrupted;

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = @status, reason = @reason, interrupted_at = COALESCE(CASE WHEN status = 5 THEN interrupted_at END, now()), finished_at = CASE WHEN @status = 13 THEN now() END, job_token_hash = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)nodeJobStatus });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, nodeJobStatus, nodeJobReason, nodeJobMeasures, commandTimeout, cancellationToken);
                await npgsqlConnection.InsertNodeJobEventAsync([jobId], isExpired ? NodeEventType.JobExpired : NodeEventType.JobInterrupted, NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);

                if (isExpired)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: job {JobId} of node {NodeId} expired after {Attempts} attempts", nameof(AbandonNodeJobAsync), jobId, nodeId, nodeJob.Attempts);
                }
            }

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
