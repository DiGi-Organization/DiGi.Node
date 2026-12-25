using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.workflow_step</c> where it is missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_WorkflowStep(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.WorkflowStep} (
                    workflow_id uuid NOT NULL REFERENCES {Constants.TableName.Workflow} (id) ON DELETE CASCADE,
                    step_id text NOT NULL,
                    package_hash text,
                    status smallint NOT NULL,
                    memo_key text,
                    failed_count integer NOT NULL DEFAULT 0,
                    total_count integer,
                    outputs jsonb,
                    report jsonb,
                    PRIMARY KEY (workflow_id, step_id)
                );

                ALTER TABLE {Constants.TableName.WorkflowStep} ADD COLUMN IF NOT EXISTS outputs jsonb;

                ALTER TABLE {Constants.TableName.WorkflowStep} ADD COLUMN IF NOT EXISTS report jsonb;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
