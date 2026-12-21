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
        /// Asks a machine to give a job back to the queue, on the word of one of its owners on the web (15 §5.1). Only a job that may run again, and that holds a part of the machine, can be handed back.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that holds the job.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The owner who asks.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> HandBackNodeJobAsync(this NpgsqlConnection? npgsqlConnection, Guid? nodeId, Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeId is null)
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

            bool isOwner = false;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} WHERE node_id = @node_id AND user_id = @user_id AND role = 1 AND accepted_at IS NOT NULL AND revoked_at IS NULL);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                isOwner = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }

            if (!isOwner || nodeJob.ClaimedNodeId != nodeId)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
            }

            if (nodeJob.Status == NodeJobStatus.CancelRequested && nodeJob.Reason == NodeJobReason.HandedBack)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Repeated, nodeJob);
            }

            bool isIdempotent;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT idempotent FROM {Constants.TableName.Package} WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeJob.PackageId });
                isIdempotent = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }

            if (!isIdempotent || nodeJob.Status is not (NodeJobStatus.Claimed or NodeJobStatus.Running))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = 4, reason = @reason WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)NodeJobReason.HandedBack });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
