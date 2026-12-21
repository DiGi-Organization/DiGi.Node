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
        /// Records that a machine stopped the worker of a job: the confirmation of a cancel or a hand-back, or a cancel made at the machine (04 §5). It is taken for the current claim also after its lease lapsed and the job reads interrupted.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobReason">Why the machine stopped it when nothing asked for it, such as at the machine.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> AcknowledgeNodeJobCancellationAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            NodeJobReason nodeJobReason,
            NodeJobMeasures? nodeJobMeasures,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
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

            if (nodeJob.Status == NodeJobStatus.Canceled || (nodeJob.Status == NodeJobStatus.Queued && nodeJob.Reason == NodeJobReason.HandedBack))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Repeated, nodeJob);
            }

            // Interrupted as well: the stop may be reported after the lease lapsed, and the job must not run again.
            if (nodeJob.Status is not (NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested or NodeJobStatus.Interrupted))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            if (nodeJob.Status == NodeJobStatus.CancelRequested && nodeJob.Reason == NodeJobReason.HandedBack)
            {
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
                NodeJobReason nodeJobReason_Result = nodeJob.Status == NodeJobStatus.CancelRequested ? nodeJob.Reason : nodeJobReason == NodeJobReason.Undefined ? NodeJobReason.AtMachine : nodeJobReason;

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = 12, reason = @reason, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason_Result });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Canceled, nodeJobReason_Result, nodeJobMeasures, commandTimeout, cancellationToken);
                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobCanceled, nodeJobReason_Result == NodeJobReason.User ? NodeEventSeverity.Notice : NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);
            }

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
