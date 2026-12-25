using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// "Disconnect all machines of this account" (04 §5.2, D104): ends every job of the account that is not finished, removes the machines it owns and tells it once.
        /// <para>The jobs become <c>Canceled</c> with the reason <c>StoppedByOperator</c> in one step, so a result that arrives a moment later is refused. A machine the account alone owns is removed as in 04 §2.3: revoked, every grant on it ended, its sessions deleted, and the jobs of other accounts that name it cancelled as a deletion does. A machine another account owns as well, and a machine the account only had a grant on, lose only the grants of this account. Nothing else is deleted: results, scripts, job history and settings stay, and so do the jobs and machines of every other account.</para>
        /// <para>The account gets one event of severity <c>Security</c> with the numbers, also when it had no machine and no job. Everything happens in one transaction, under the lock of the service that a stop takes, so a claim already under way finishes first and none starts until the commit.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeUser">The account to disconnect.</param>
        /// <param name="reason">Why the operator does it; it is logged.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, the numbers of machines and jobs it ended, and the machines to wake.</returns>
        public static async Task<NodeDisconnectResult> DisconnectNodeAccountAsync(this NpgsqlConnection? npgsqlConnection, NodeUser? nodeUser, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeDisconnectResult(NodeTransitionOutcome.Undefined);
            }

            if (nodeUser is null || string.IsNullOrWhiteSpace(reason))
            {
                return new NodeDisconnectResult(NodeTransitionOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeDisconnectResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // Exclusive, as a stop takes it: a claim already under way finishes first, and none starts until the commit. The lock of the account keeps a pairing of the account out meanwhile.
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@service)); SELECT pg_advisory_xact_lock(hashtext(@account), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("service", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // The jobs first: every one that is not finished, waiting ones included, goes to Canceled in one step and not through CancelRequested.
            string commandText_Cancel = $@"
                UPDATE {Constants.TableName.Job} SET status = 12, reason = {(short)NodeJobReason.StoppedByOperator}, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL,
                    delivery_token_hash = NULL, delivery_token_claim_id = NULL, delivery_token_expires_at = NULL
                WHERE user_id = @user_id AND status < 10
                RETURNING id, claimed_node_id;";

            List<Guid> jobIds = [];
            HashSet<Guid> nodeIds = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Cancel, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    jobIds.Add(npgsqlDataReader.GetGuid(0));
                    if (npgsqlDataReader["claimed_node_id"] is Guid claimedNodeId)
                    {
                        nodeIds.Add(claimedNodeId);
                    }
                }
            }

            string commandText_Claim = $@"
                UPDATE {Constants.TableName.JobClaim} c SET ended_at = now(), end_status = 12, reason = {(short)NodeJobReason.StoppedByOperator}
                FROM {Constants.TableName.Job} j
                WHERE j.id = ANY (@ids) AND c.id = j.claim_id AND c.ended_at IS NULL;";

            foreach (Guid[] jobIds_Batch in jobIds.Chunk(1000))
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText_Claim, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = jobIds_Batch });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.InsertNodeJobEventAsync(jobIds, NodeEventType.JobCanceled, NodeEventSeverity.Warning, NodeEventActor.Operator, commandTimeout, cancellationToken);

            // The machines the account owns: one that another account owns as well only loses this owner, any other is removed. The machine rows are locked, so a co-owner that leaves at the same time cannot leave a machine without an owner (05 §2).
            string commandText_Nodes = $@"
                SELECT a.node_id,
                    NOT EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} o WHERE o.node_id = a.node_id AND o.user_id <> @user_id AND o.role = 1 AND o.accepted_at IS NOT NULL AND o.revoked_at IS NULL)
                FROM {Constants.TableName.NodeAccess} a
                JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                WHERE a.user_id = @user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL
                FOR UPDATE OF n;";

            List<(Guid NodeId, bool IsOnlyOwner)> nodes = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Nodes, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodes.Add((npgsqlDataReader.GetGuid(0), npgsqlDataReader.GetBoolean(1)));
                }
            }

            foreach ((Guid nodeId, bool isOnlyOwner) in nodes)
            {
                nodeIds.Add(nodeId);
                if (!isOnlyOwner)
                {
                    continue;
                }

                // As a deletion of the machine (04 §2.3): revoked, every grant ended, the sessions gone, the jobs that name it cancelled.
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Node} SET revoked_at = now() WHERE id = @id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET revoked_at = now(), is_default = false WHERE node_id = @id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await using (NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.NodeSession} WHERE node_id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.CancelNodeJobsForNodeAsync(nodeId, NodeJobReason.NodeDeleted, commandTimeout, cancellationToken);
                await npgsqlConnection.DeleteNodeAiRulesAsync(nodeId, commandTimeout, cancellationToken);
            }

            // Every grant of the account that is left ends: its ownership of a shared machine and the grants it only held as a member. The grants of other accounts stay.
            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET revoked_at = now(), is_default = false WHERE user_id = @user_id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // One event for the account, whatever it lost, so it can see that this happened.
            JsonObject data = new()
            {
                ["count"] = $"{nodes.Count.ToString(CultureInfo.InvariantCulture)} machines, {jobIds.Count.ToString(CultureInfo.InvariantCulture)} jobs",
                ["machines"] = nodes.Count,
                ["jobs"] = jobIds.Count,
            };

            await npgsqlConnection.InsertNodeEventAsync(nodeUser, NodeEventType.AccountDisconnected, NodeEventSeverity.Security, NodeEventActor.Operator, data, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            await npgsqlConnection.StopNodeWorkflowsAsync(userId: nodeUser.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: account {UserId} is disconnected, {NodeCount} machines removed, {JobCount} jobs ended; reason {Reason}", nameof(DisconnectNodeAccountAsync), nodeUser.UserId, nodes.Count, jobIds.Count, reason!);

            return new NodeDisconnectResult(NodeTransitionOutcome.Done, nodes.Count, jobIds.Count, nodeIds);
        }
    }
}
