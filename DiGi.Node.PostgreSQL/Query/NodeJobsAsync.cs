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
        /// Gets the jobs of one account, newest first, without their input, checkpoint and result, which only one job read at a time carries: a list of them has no bound on its size.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="count">The maximum number of jobs to read.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="nodeJobStatus">The status to keep, as it reads now; null keeps every job.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read.</returns>
        public static async Task<List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(this NpgsqlConnection? npgsqlConnection, int userId, int count = 100, DateTimeOffset? graceEndsAt = null, DiGi.Node.Enums.NodeJobStatus? nodeJobStatus = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            // A claim whose lease ran out reads as Interrupted, and a cancel request as Canceled or Queued, before the
            // sweep stores it, so a filter reads the stored statuses that can show as the one asked for and keeps only those that do. The queued and running
            // jobs of an account are few, so reading more than asked for before the filter is cheap.
            short[]? statuses = nodeJobStatus switch
            {
                null => null,
                DiGi.Node.Enums.NodeJobStatus.Interrupted => [(short)DiGi.Node.Enums.NodeJobStatus.Interrupted, (short)DiGi.Node.Enums.NodeJobStatus.Claimed, (short)DiGi.Node.Enums.NodeJobStatus.Running],
                DiGi.Node.Enums.NodeJobStatus.Queued => [(short)DiGi.Node.Enums.NodeJobStatus.Queued, (short)DiGi.Node.Enums.NodeJobStatus.CancelRequested],
                DiGi.Node.Enums.NodeJobStatus.Canceled => [(short)DiGi.Node.Enums.NodeJobStatus.Canceled, (short)DiGi.Node.Enums.NodeJobStatus.CancelRequested],
                DiGi.Node.Enums.NodeJobStatus nodeJobStatus_Temp => [(short)nodeJobStatus_Temp],
            };

            await using NpgsqlCommand npgsqlCommand = new($"SELECT id, user_id, email, package_id, target, node_id, request_id, claimed_node_id, claim_id, NULL::text AS input, memory_limit_mib, status, reason, progress_current, progress_total, progress_message, attempts, NULL::text AS checkpoint, checkpoint_seq, NULL::text AS result, error_type, error_message, claimed_at, interrupted_at, created_at, started_at, finished_at, finished_late, now() AS now FROM {Constants.TableName.Job} WHERE user_id = @user_id AND (@statuses IS NULL OR status = ANY (@statuses)) ORDER BY created_at DESC, id LIMIT @count;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.AddWithValue("user_id", userId);
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("statuses", NpgsqlDbType.Array | NpgsqlDbType.Smallint) { Value = (object?)statuses ?? DBNull.Value });
            npgsqlCommand.Parameters.AddWithValue("count", nodeJobStatus is null ? count : Math.Max(count, DiGi.Node.Constants.Limit.MaxTake));

            try
            {
                List<DiGi.Node.Classes.NodeJob> nodeJobs = [];

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DiGi.Node.Classes.NodeJob? nodeJob = npgsqlDataReader.NodeJob(new DateTimeOffset((DateTime)npgsqlDataReader["now"]), graceEndsAt);

                    if (nodeJob is not null && (nodeJobStatus is null || nodeJob.Status == nodeJobStatus) && nodeJobs.Count < count)
                    {
                        nodeJobs.Add(nodeJob);
                    }
                }

                return nodeJobs;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}