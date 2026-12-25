using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.job</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Job(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Job} (
                    id uuid PRIMARY KEY,
                    user_id integer NOT NULL,
                    email text NOT NULL,
                    package_id uuid NOT NULL REFERENCES {Constants.TableName.Package} (id),
                    target smallint NOT NULL,
                    node_id uuid,
                    preferred_node_id uuid,
                    preferred_until timestamptz,
                    request_id uuid,
                    created_by smallint NOT NULL,
                    allowed_node_ids uuid[],
                    permission jsonb,
                    access_token_id uuid,
                    created_by_model text,
                    created_by_model_id uuid,
                    resume_from_job_id uuid,
                    claimed_node_id uuid,
                    claim_id uuid,
                    input jsonb NOT NULL,
                    status smallint NOT NULL,
                    reason smallint NOT NULL DEFAULT 0,
                    memory_limit_mib integer,
                    estimate jsonb,
                    corrected_from_job_id uuid,
                    progress_current bigint,
                    progress_total bigint,
                    progress_message text,
                    progress_seq integer NOT NULL DEFAULT 0,
                    claimed_at timestamptz,
                    interrupted_at timestamptz,
                    handed_back_at timestamptz,
                    handed_back_node_id uuid,
                    reserved_threads integer NOT NULL DEFAULT 0,
                    reserved_memory_mib integer NOT NULL DEFAULT 0,
                    reserved_disk_gib integer NOT NULL DEFAULT 0,
                    attempts integer NOT NULL DEFAULT 0,
                    checkpoint jsonb,
                    checkpoint_seq integer NOT NULL DEFAULT 0,
                    checkpoint_at timestamptz,
                    job_token_hash text,
                    delivery_token_hash text,
                    delivery_token_claim_id uuid,
                    delivery_token_expires_at timestamptz,
                    result jsonb,
                    activity_summary jsonb,
                    error_type text,
                    error_message text,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    started_at timestamptz,
                    finished_at timestamptz,
                    finished_late boolean NOT NULL DEFAULT false,
                    workflow_id uuid,
                    step_id text,
                    memo_key text,
                    input_artifacts text[],
                    output_artifacts text[],
                    outputs jsonb,
                    element_index integer,
                    element_count integer NOT NULL DEFAULT 1,
                    reused_at timestamptz,
                    map_rows integer,
                    map_serial bigint,
                    CHECK ((preferred_node_id IS NULL) = (preferred_until IS NULL))
                );

                ALTER TABLE {Constants.TableName.Job}
                    ADD COLUMN IF NOT EXISTS step_id text,
                    ADD COLUMN IF NOT EXISTS memo_key text,
                    ADD COLUMN IF NOT EXISTS input_artifacts text[],
                    ADD COLUMN IF NOT EXISTS output_artifacts text[],
                    ADD COLUMN IF NOT EXISTS outputs jsonb,
                    ADD COLUMN IF NOT EXISTS element_index integer,
                    ADD COLUMN IF NOT EXISTS element_count integer NOT NULL DEFAULT 1,
                    ADD COLUMN IF NOT EXISTS reused_at timestamptz,
                    ADD COLUMN IF NOT EXISTS map_rows integer,
                    ADD COLUMN IF NOT EXISTS map_serial bigint;

                CREATE SEQUENCE IF NOT EXISTS {Constants.TableName.MapSerial};

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobMap} ON {Constants.TableName.Job} (workflow_id, map_serial) WHERE map_serial IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobUser} ON {Constants.TableName.Job} (user_id, created_at DESC);

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.JobRequest} ON {Constants.TableName.Job} (user_id, request_id) WHERE request_id IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobClaimOrder} ON {Constants.TableName.Job} (claimed_at ASC NULLS FIRST, created_at ASC) WHERE status = 1;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobLease} ON {Constants.TableName.Job} (claimed_at) WHERE status IN (2, 3, 4);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobHeld} ON {Constants.TableName.Job} (claimed_node_id) WHERE status IN (2, 3, 4);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobInterrupted} ON {Constants.TableName.Job} (interrupted_at) WHERE status = 5;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobAwaitingApproval} ON {Constants.TableName.Job} (created_at) WHERE status = 6;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobPackage} ON {Constants.TableName.Job} (package_id);

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.JobToken} ON {Constants.TableName.Job} (job_token_hash) WHERE job_token_hash IS NOT NULL;

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.JobDeliveryToken} ON {Constants.TableName.Job} (delivery_token_hash) WHERE delivery_token_hash IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobAttempts} ON {Constants.TableName.Job} (attempts);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobWorkflow} ON {Constants.TableName.Job} (workflow_id, step_id) WHERE workflow_id IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.JobMemo} ON {Constants.TableName.Job} (user_id, memo_key) WHERE memo_key IS NOT NULL AND status = 10;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
