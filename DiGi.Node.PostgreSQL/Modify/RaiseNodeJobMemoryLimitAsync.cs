using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Queues a job of a mapped step again, once, with the most memory its signed manifest allows (25 §2, D126), so one large element does not cost its whole part.
        /// <para>Nothing is done for a single job, for a user's package, without an upper end, for a job whose limit was raised before, without an attempt left, or when no machine the job may go to gives a job that much.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside the transaction that holds the row of the job.</param>
        /// <param name="jobId">The job that needed more memory than it had.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the job waits again.</returns>
        public static async Task<bool> RaiseNodeJobMemoryLimitAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Job} j
                SET status = {(int)NodeJobStatus.Queued}, reason = {(int)NodeJobReason.MemoryLimit}, memory_limit_mib = p.memory_max_mib, interrupted_at = NULL, job_token_hash = NULL,
                    progress_current = NULL, progress_total = NULL, progress_message = NULL, preferred_node_id = NULL, preferred_until = NULL
                FROM {Constants.TableName.Package} p
                WHERE j.id = @id AND p.id = j.package_id AND p.trust = {(int)PackageTrust.System} AND p.disabled_at IS NULL
                  AND j.workflow_id IS NOT NULL AND j.element_index IS NOT NULL AND j.memory_limit_mib IS NULL
                  AND p.memory_max_mib > p.memory_limit_mib AND j.attempts < p.max_attempts
                  AND EXISTS (
                    SELECT 1 FROM {Constants.TableName.NodeAccess} a
                    JOIN {Constants.TableName.Node} n ON n.id = a.node_id AND n.revoked_at IS NULL
                    WHERE a.user_id = j.user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
                      AND n.budget_memory_mib >= p.memory_max_mib
                      AND (j.node_id IS NULL OR n.id = j.node_id)
                      AND (j.target <> {(int)NodeJobTarget.OwnNodes} OR a.role = {(int)NodeAccessRole.Owner})
                      AND (j.allowed_node_ids IS NULL OR n.id = ANY (j.allowed_node_ids)));";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
