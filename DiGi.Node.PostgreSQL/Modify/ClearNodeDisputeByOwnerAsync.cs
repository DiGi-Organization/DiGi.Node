using DiGi.Node.Enums;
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
        /// Clears the dispute mark of a machine for one of its owners and tells the owners (07 §6). A mark after <see cref="DiGi.Node.Constants.Limit.OwnerClearableDisputes"/> cleared marks within <see cref="DiGi.Node.Constants.Duration.DisputeWindow"/> before it stays, however late the owner asks: only the operator clears it.
        /// <para>The row of the machine is locked first, so that a grant that ends at the same moment counts.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="userId">The account that clears the mark; it must hold an active owner grant on the machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeTransitionOutcome.Done"/> when the mark was cleared, <see cref="NodeTransitionOutcome.Repeated"/> when the machine has none, <see cref="NodeTransitionOutcome.NotFound"/> for no machine, a removed one or one the account does not own, <see cref="NodeTransitionOutcome.Conflict"/> for a mark only the operator can clear, <see cref="NodeTransitionOutcome.Undefined"/> without a database.</returns>
        public static async Task<NodeTransitionOutcome> ClearNodeDisputeByOwnerAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return NodeTransitionOutcome.Undefined;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            bool isDisputed;
            long count_Earlier;
            string commandText = $@"
                SELECT n.disputed_at IS NOT NULL AS disputed,
                       (SELECT count(*) FROM unnest(n.disputed_history) AS t WHERE t >= n.disputed_at - @window) AS earlier
                FROM {Constants.TableName.Node} n
                WHERE n.id = @id AND n.revoked_at IS NULL
                FOR UPDATE;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("window", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.DisputeWindow });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return NodeTransitionOutcome.NotFound;
                }

                isDisputed = (bool)npgsqlDataReader["disputed"];
                count_Earlier = (long)npgsqlDataReader["earlier"];
            }

            System.Collections.Generic.List<int>? ownerUserIds = await npgsqlConnection.NodeOwnerUserIdsAsync(nodeId, commandTimeout, cancellationToken);
            if (ownerUserIds is null)
            {
                return NodeTransitionOutcome.Undefined;
            }

            if (!ownerUserIds.Contains(userId))
            {
                return NodeTransitionOutcome.NotFound;
            }

            if (!isDisputed)
            {
                return NodeTransitionOutcome.Repeated;
            }

            if (count_Earlier >= DiGi.Node.Constants.Limit.OwnerClearableDisputes)
            {
                return NodeTransitionOutcome.Conflict;
            }

            await npgsqlConnection.RemoveNodeDisputeMarkAsync(nodeId, commandTimeout, cancellationToken);
            await npgsqlConnection.InsertNodeOwnerEventAsync(nodeId, NodeEventType.NodeDisputeCleared, NodeEventSeverity.Info, NodeEventActor.User, commandTimeout, cancellationToken);

            await npgsqlTransaction.CommitAsync(cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Method}: account {UserId} cleared the dispute of machine {NodeId}", nameof(ClearNodeDisputeByOwnerAsync), userId, nodeId);

            return NodeTransitionOutcome.Done;
        }
    }
}
