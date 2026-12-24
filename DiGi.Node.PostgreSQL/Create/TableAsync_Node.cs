using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.node</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Node(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Node} (
                    id uuid PRIMARY KEY,
                    user_id integer NOT NULL,
                    email text NOT NULL,
                    public_key text NOT NULL UNIQUE,
                    key_kind smallint NOT NULL,
                    key_created_at timestamptz NOT NULL,
                    pending_public_key text UNIQUE,
                    pending_key_kind smallint,
                    pending_since timestamptz,
                    machine_name text NOT NULL,
                    display_name text,
                    app_version text,
                    worker_version text,
                    runtime_api integer,
                    specification jsonb,
                    specification_hash text,
                    specification_at timestamptz,
                    logical_processors integer,
                    memory_mib integer,
                    free_disk_gib integer,
                    gpu_memory_mib integer,
                    benchmark_multi_thread integer,
                    max_cpu_percent smallint,
                    on_battery boolean,
                    run_on_battery boolean,
                    budget_threads integer,
                    budget_memory_mib integer,
                    budget_disk_gib integer,
                    max_concurrent_jobs integer,
                    cpu_percent smallint CHECK (cpu_percent BETWEEN 0 AND 100),
                    available_memory_mib integer,
                    owner_jobs_first boolean NOT NULL DEFAULT true,
                    os_build integer,
                    sandbox_ok boolean,
                    state smallint NOT NULL DEFAULT 0,
                    busy_reason smallint NOT NULL DEFAULT 0,
                    accept_shared_jobs boolean NOT NULL DEFAULT false,
                    down_kbps integer,
                    rtt_ms integer,
                    last_seen_at timestamptz,
                    disputed_at timestamptz,
                    disputed_job_id uuid,
                    disputed_evidence jsonb,
                    disputed_history timestamptz[],
                    last_ip_country text,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    revoked_at timestamptz
                ) WITH (fillfactor = 70);

                ALTER TABLE {Constants.TableName.Node} ADD COLUMN IF NOT EXISTS disputed_evidence jsonb;
                ALTER TABLE {Constants.TableName.Node} ADD COLUMN IF NOT EXISTS disputed_history timestamptz[];

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.NodeUser} ON {Constants.TableName.Node} (user_id);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
