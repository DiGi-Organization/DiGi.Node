using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.workflow</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Workflow(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Workflow} (
                    id uuid PRIMARY KEY,
                    owner_user_id integer NOT NULL,
                    owner_email text NOT NULL,
                    request_id uuid,
                    definition_hash text NOT NULL,
                    definition jsonb NOT NULL,
                    parameters jsonb,
                    input_artifacts text[],
                    target smallint NOT NULL,
                    node_id uuid,
                    status smallint NOT NULL,
                    reason smallint NOT NULL DEFAULT 0,
                    reserved_bytes bigint NOT NULL DEFAULT 0,
                    created_by smallint NOT NULL,
                    access_token_id uuid,
                    permission jsonb,
                    allowed_node_ids uuid[],
                    created_at timestamptz NOT NULL DEFAULT now(),
                    finished_at timestamptz,
                    stuck_since timestamptz,
                    trial boolean NOT NULL DEFAULT false,
                    estimate jsonb
                );

                ALTER TABLE {Constants.TableName.Workflow} ADD COLUMN IF NOT EXISTS input_artifacts text[], ADD COLUMN IF NOT EXISTS stuck_since timestamptz,
                    ADD COLUMN IF NOT EXISTS trial boolean NOT NULL DEFAULT false, ADD COLUMN IF NOT EXISTS estimate jsonb;
                CREATE INDEX IF NOT EXISTS {Constants.IndexName.WorkflowOwner} ON {Constants.TableName.Workflow} (owner_user_id, created_at DESC);

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.WorkflowRequest} ON {Constants.TableName.Workflow} (owner_user_id, request_id) WHERE request_id IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.WorkflowActive} ON {Constants.TableName.Workflow} (created_at) WHERE status < 10;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
