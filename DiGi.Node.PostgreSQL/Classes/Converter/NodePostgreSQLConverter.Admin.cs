using DiGi.Node.Classes;
using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The actions of the operator routes that are not a stop of the service: the disconnection of an account and the lookup of a published package (04 §5.2, 06 §7). The stops themselves are in the sweep half of this class.
    /// </summary>
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// "Disconnect all machines of this account": ends its jobs, removes its machines and tells it once.
        /// </summary>
        /// <param name="nodeUser">The account to disconnect.</param>
        /// <param name="reason">Why the operator does it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, the numbers of machines and jobs it ended, and the machines to wake.</returns>
        public async Task<NodeDisconnectResult> DisconnectNodeAccountAsync(NodeUser? nodeUser, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeDisconnectResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DisconnectNodeAccountAsync(nodeUser, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the id of the package stored for a content address.
        /// </summary>
        /// <param name="sha256">The SHA-256 of the ZIP, lowercase hexadecimal.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id, or null when no package has that hash, when the input is blank, or without a connection.</returns>
        public async Task<Guid?> NodePackageIdBySha256Async(string? sha256, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(npgsqlConnection, sha256, commandTimeout, cancellationToken);
        }
    }
}
