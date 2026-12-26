using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.event</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Event(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Event} (
                    id uuid PRIMARY KEY,
                    recipient_user_id integer NOT NULL,
                    recipient_email text NOT NULL,
                    type smallint NOT NULL,
                    severity smallint NOT NULL,
                    actor smallint NOT NULL,
                    node_id uuid,
                    job_id uuid,
                    workflow_id uuid,
                    access_id uuid,
                    data jsonb,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    read_at timestamptz,
                    resolved_at timestamptz,
                    emailed_at timestamptz
                );

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.EventRecipient} ON {Constants.TableName.Event} (recipient_user_id, created_at DESC);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.EventUnread} ON {Constants.TableName.Event} (recipient_user_id) WHERE read_at IS NULL AND severity >= 3;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.EventUnsent} ON {Constants.TableName.Event} (created_at) WHERE emailed_at IS NULL AND severity >= 2;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.EventNode} ON {Constants.TableName.Event} (node_id, created_at DESC) WHERE node_id IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.EventOpenDecision} ON {Constants.TableName.Event} (recipient_user_id) WHERE severity = 4 AND resolved_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
