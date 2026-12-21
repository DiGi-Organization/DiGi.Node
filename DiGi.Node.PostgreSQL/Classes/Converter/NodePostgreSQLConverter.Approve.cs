using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// Reads and writes the database <c>node_main</c>: the approval of a pairing and the owners of a machine.
    /// </summary>
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Approves a pairing and creates the machine it names, in one transaction, optionally replacing another machine of the account.
        /// </summary>
        /// <param name="nodePairing">The pairing row as it was read.</param>
        /// <param name="nodeUser">The account that approves.</param>
        /// <param name="name">The name the user gives the machine, or null.</param>
        /// <param name="replaceNodeId">The machine of the caller that the new one takes the place of, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the approval, with the id of the new machine when there is one.</returns>
        public async Task<NodeApproveResult> ApproveNodePairingAsync(NodePairing? nodePairing, NodeUser? nodeUser, string? name, Guid? replaceNodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeApproveResult(NodeApproveOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(npgsqlConnection, nodePairing, nodeUser, name, replaceNodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the accounts that hold an active owner grant on a machine.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The account ids, empty when no owner is left; null when it could not be read or without a connection.</returns>
        public async Task<List<int>?> NodeOwnerUserIdsAsync(Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeOwnerUserIdsAsync(npgsqlConnection, nodeId, commandTimeout, cancellationToken);
        }
    }
}
