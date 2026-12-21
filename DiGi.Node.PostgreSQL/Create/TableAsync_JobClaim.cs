using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.job_claim</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_JobClaim(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.JobClaim} (
                    id uuid PRIMARY KEY,
                    job_id uuid NOT NULL REFERENCES {Constants.TableName.Job} (id) ON DELETE CASCADE,
                    node_id uuid NOT NULL,
                    claimed_at timestamptz NOT NULL,
                    ended_at timestamptz,
                    end_status smallint,
                    reason smallint,
                    resumed_from_claim_id uuid,
                    peak_memory_mib integer,
                    cpu_seconds double precision,
                    run_seconds double precision,
                    input_bytes bigint,
                    output_bytes bigint,
                    granted_threads integer,
                    speed_single integer,
                    units bigint
                );

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobClaimJob} ON {Constants.TableName.JobClaim} (job_id, claimed_at);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobClaimNode} ON {Constants.TableName.JobClaim} (node_id, claimed_at DESC);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
