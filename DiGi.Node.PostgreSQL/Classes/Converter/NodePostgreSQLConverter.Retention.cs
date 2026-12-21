using DiGi.Node.Interfaces;
using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Brings node_main in line with the accounts that exist.
        /// </summary>
        /// <param name="userDirectory">The directory of the accounts.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What changed, or null when nothing could be done.</returns>
        public async Task<NodeReconcileResult?> ReconcileNodeAccountsAsync(IUserDirectory? userDirectory, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ReconcileNodeAccountsAsync(userDirectory, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes what is older than its retention period.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What was deleted, or null when the settings could not be read.</returns>
        public async Task<NodeRetentionResult?> DeleteExpiredNodeDataAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DeleteExpiredNodeDataAsync(commandTimeout, cancellationToken);
        }
    }
}
