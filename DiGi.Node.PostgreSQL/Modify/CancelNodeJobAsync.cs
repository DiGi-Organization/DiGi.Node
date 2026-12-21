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
        /// Cancels a job from the web: by its creator, or by an owner of the machine that holds it or that it names (04 §5).
        /// <para>A waiting or interrupted job ends at once. A job with a live claim is asked to stop, and ends when its machine confirms or its lease runs out; a cancel wins over a hand-back in progress.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account that cancels.</param>
        /// <param name="nodeId">The machine, when an owner cancels a job on it; null when the creator cancels.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> CancelNodeJobAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int userId, Guid? nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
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

            NodeJobReason nodeJobReason = NodeJobReason.User;
            if (nodeId is null)
            {
                // Another account's job looks like no job.
                if (nodeJob.UserId != userId)
                {
                    return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
                }
            }
            else
            {
                bool isOwner = false;
                await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} WHERE node_id = @node_id AND user_id = @user_id AND role = 1 AND accepted_at IS NOT NULL AND revoked_at IS NULL);", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId.Value });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                    isOwner = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
                }

                if (!isOwner || (nodeJob.ClaimedNodeId != nodeId && nodeJob.NodeId != nodeId))
                {
                    return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
                }

                nodeJobReason = nodeJob.UserId == userId ? NodeJobReason.User : NodeJobReason.NodeOwner;
            }

            if (nodeJob.Status == NodeJobStatus.Canceled || (nodeJob.Status == NodeJobStatus.CancelRequested && nodeJob.Reason != NodeJobReason.HandedBack))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Repeated, nodeJob);
            }

            if ((int)nodeJob.Status >= 10)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            bool hasLease = nodeJob.Status is NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested;
            string commandText = hasLease
                ? $"UPDATE {Constants.TableName.Job} SET status = 4, reason = @reason WHERE id = @id;"
                : $"UPDATE {Constants.TableName.Job} SET status = 12, reason = @reason, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL WHERE id = @id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            if (!hasLease)
            {
                if (nodeJob.Status == NodeJobStatus.Interrupted && nodeJob.ClaimId is Guid claimId)
                {
                    await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Canceled, nodeJobReason, null, commandTimeout, cancellationToken);
                }

                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobCanceled, nodeJobReason == NodeJobReason.User ? NodeEventSeverity.Notice : NodeEventSeverity.Warning, nodeJobReason == NodeJobReason.User ? NodeEventActor.User : NodeEventActor.NodeOwner, commandTimeout, cancellationToken);
            }

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
