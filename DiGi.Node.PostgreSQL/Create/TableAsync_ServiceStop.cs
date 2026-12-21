using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.service_stop</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_ServiceStop(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.ServiceStop} (
                    id uuid PRIMARY KEY,
                    stopped_at timestamptz NOT NULL DEFAULT now(),
                    stop_reason text NOT NULL,
                    resumed_at timestamptz,
                    resume_reason text
                );

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.ServiceStopOpen} ON {Constants.TableName.ServiceStop} ((true)) WHERE resumed_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
