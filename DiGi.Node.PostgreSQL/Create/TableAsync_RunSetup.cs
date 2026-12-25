using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.run_setup</c> where it is missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// <para>The size of <c>parameters</c> is checked by the service on the bytes that were sent, not here: the stored text of <c>jsonb</c> is longer.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_RunSetup(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.RunSetup} (
                    id uuid PRIMARY KEY,
                    user_id integer NOT NULL,
                    name text NOT NULL,
                    package_name text,
                    workflow_name text,
                    trust smallint NOT NULL,
                    version text NOT NULL,
                    parameters jsonb NOT NULL,
                    target smallint NOT NULL,
                    node_id uuid,
                    shared_data_writer boolean NOT NULL DEFAULT false,
                    last_job_id uuid,
                    last_workflow_id uuid,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    updated_at timestamptz NOT NULL DEFAULT now(),
                    UNIQUE (user_id, name),
                    CHECK ((package_name IS NULL) <> (workflow_name IS NULL))
                );";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
