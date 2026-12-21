using DiGi.Node.Classes;
using Npgsql;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Gets what an account uses of the limits that are counted in the database: its machines, its queued and running jobs and the jobs it created in the last hour.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>One usage per counted limit, or null without a connection or when the counts could not be read.</returns>
        public async Task<List<NodeSettingUsage>?> NodeSettingUsagesAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeSettingUsagesAsync(npgsqlConnection, userId, commandTimeout, cancellationToken);
        }
    }
}
