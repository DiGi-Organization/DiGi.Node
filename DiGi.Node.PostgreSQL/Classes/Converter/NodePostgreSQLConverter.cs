using DiGi.Node.PostgreSQL.Interfaces;
using DiGi.PostgreSQL.Classes;
using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// Reads and writes the database <c>node_main</c>: machines, packages, jobs, events and settings.
    /// </summary>
    public partial class NodePostgreSQLConverter : PostgreSQLConverter<DiGi.Node.Classes.Node>, INodePostgreSQLConverter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodePostgreSQLConverter"/> class.
        /// </summary>
        /// <param name="connectionData">The connection to <c>node_main</c>.</param>
        public NodePostgreSQLConverter(ConnectionData? connectionData)
            : base(connectionData)
        {
        }

        /// <summary>
        /// Creates the tables and indexes where they are missing.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the tables exist, false without a connection.</returns>
        public async Task<bool> CreateTablesAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await Create.TablesAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }
    }
}
