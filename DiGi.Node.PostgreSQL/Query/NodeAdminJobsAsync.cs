using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the jobs of every account for the operator, newest first (04, operator routes, D92). The input, the result, the progress text and the error message are never read, because each of them can quote data.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeJobStatus">Only jobs that read as this status, or null for any.</param>
        /// <param name="nodeId">Only jobs this machine claimed, or that name it and no machine claimed, or null for any.</param>
        /// <param name="count">The largest number of jobs to return.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs; an empty list when there is none or a table is missing, or null without a connection.</returns>
        public static async Task<List<NodeAdminJob>?> NodeAdminJobsAsync(this NpgsqlConnection? npgsqlConnection, NodeJobStatus? nodeJobStatus = null, Guid? nodeId = null, int count = 100, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT j.id, j.user_id, j.email, j.package_id, j.target, j.node_id, j.request_id, j.claimed_node_id, j.claim_id, NULL::text AS input, j.memory_limit_mib, j.status, j.reason,
                    j.progress_current, j.progress_total, NULL::text AS progress_message, j.attempts, NULL::text AS checkpoint, j.checkpoint_seq, NULL::text AS result, j.error_type, NULL::text AS error_message,
                    j.claimed_at, j.interrupted_at, j.created_at, j.started_at, j.finished_at, j.finished_late, j.created_by, j.permission, j.estimate, j.workflow_id, now() AS now,
                    p.name AS package_name, p.version AS package_version, n.id AS machine_id, COALESCE(n.display_name, n.machine_name) AS admin_machine_name
                FROM {Constants.TableName.Job} j
                LEFT JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                LEFT JOIN {Constants.TableName.Node} n ON n.id = COALESCE(j.claimed_node_id, j.node_id)
                WHERE (@statuses IS NULL OR j.status = ANY (@statuses)) AND (@node_id IS NULL OR COALESCE(j.claimed_node_id, j.node_id) = @node_id)
                ORDER BY j.created_at DESC, j.id
                LIMIT @count;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("statuses", NpgsqlDbType.Array | NpgsqlDbType.Smallint) { Value = (object?)nodeJobStatus.NodeJobStoredStatuses() ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("count", NpgsqlDbType.Integer) { Value = nodeJobStatus is null ? count : Math.Max(count, DiGi.Node.Constants.Limit.MaxTake) });

            try
            {
                List<NodeAdminJob> result = [];

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DiGi.Node.Classes.NodeJob? nodeJob = npgsqlDataReader.NodeJob(new DateTimeOffset((DateTime)npgsqlDataReader["now"]), graceEndsAt);
                    if (nodeJob is null || (nodeJobStatus is not null && nodeJob.Status != nodeJobStatus) || result.Count >= count)
                    {
                        continue;
                    }

                    result.Add(new NodeAdminJob(
                        nodeJob.Id,
                        nodeJob.UserId,
                        nodeJob.Email,
                        npgsqlDataReader["package_name"] as string,
                        npgsqlDataReader["package_version"] as string,
                        npgsqlDataReader["machine_id"] as Guid?,
                        npgsqlDataReader["admin_machine_name"] as string,
                        nodeJob.Status,
                        nodeJob.Reason,
                        nodeJob.ErrorType,
                        nodeJob.CreatedAt,
                        nodeJob.ClaimedAt,
                        nodeJob.StartedAt,
                        nodeJob.FinishedAt,
                        npgsqlDataReader["workflow_id"] as Guid?));
                }

                return result;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}
