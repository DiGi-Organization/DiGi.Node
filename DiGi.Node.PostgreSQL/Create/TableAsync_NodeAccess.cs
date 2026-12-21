using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.node_access</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_NodeAccess(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.NodeAccess} (
                    id uuid PRIMARY KEY,
                    node_id uuid NOT NULL REFERENCES {Constants.TableName.Node} (id) ON DELETE CASCADE,
                    user_id integer NOT NULL,
                    email text NOT NULL,
                    role smallint NOT NULL,
                    allow_user_packages boolean NOT NULL DEFAULT false,
                    allow_write boolean NOT NULL DEFAULT false,
                    approved_at_node timestamptz,
                    is_default boolean NOT NULL DEFAULT false,
                    max_job_minutes integer,
                    invited_by_user_id integer,
                    invited_by_email text,
                    invited_at timestamptz,
                    invitation_expires_at timestamptz,
                    accepted_at timestamptz,
                    revoked_at timestamptz,
                    last_served_at timestamptz,
                    UNIQUE (node_id, user_id)
                );

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.NodeAccessUser} ON {Constants.TableName.NodeAccess} (user_id) WHERE revoked_at IS NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.NodeAccessNode} ON {Constants.TableName.NodeAccess} (node_id) WHERE revoked_at IS NULL;

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.NodeAccessDefault} ON {Constants.TableName.NodeAccess} (user_id) WHERE is_default AND revoked_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
