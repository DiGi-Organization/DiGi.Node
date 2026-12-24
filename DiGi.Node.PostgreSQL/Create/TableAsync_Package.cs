using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.package</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Package(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Package} (
                    id uuid PRIMARY KEY,
                    sha256 text NOT NULL UNIQUE,
                    name text NOT NULL,
                    version text NOT NULL,
                    owner_user_id integer,
                    owner_email text,
                    trust smallint NOT NULL,
                    manifest jsonb NOT NULL,
                    manifest_bytes bytea,
                    runtime_api integer NOT NULL,
                    requires_write boolean NOT NULL DEFAULT false,
                    min_logical_processors integer,
                    min_memory_mib integer,
                    min_free_disk_gib integer,
                    min_gpu_memory_mib integer,
                    min_benchmark_multi_thread integer,
                    min_threads integer NOT NULL,
                    preferred_threads integer NOT NULL,
                    processes integer NOT NULL,
                    memory_limit_mib integer NOT NULL,
                    memory_max_mib integer,
                    requires_gpu boolean NOT NULL DEFAULT false,
                    allow_on_battery boolean NOT NULL DEFAULT true,
                    idempotent boolean NOT NULL,
                    max_attempts integer NOT NULL,
                    signature bytea NOT NULL,
                    signature_algorithm smallint NOT NULL,
                    content bytea,
                    content_path text,
                    source text,
                    created_by smallint NOT NULL,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    disabled_at timestamptz,
                    stopped_at timestamptz,
                    UNIQUE NULLS NOT DISTINCT (name, version, owner_user_id)
                );
                ALTER TABLE {Constants.TableName.Package} ADD COLUMN IF NOT EXISTS manifest_bytes bytea;
                ALTER TABLE {Constants.TableName.Package} ADD COLUMN IF NOT EXISTS stopped_at timestamptz;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
