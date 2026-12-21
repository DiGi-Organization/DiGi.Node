using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the jobs the machine must stop (04 §3, §5.1): every job it holds whose stored state is <see cref="DiGi.Node.Enums.NodeJobStatus.CancelRequested"/>, and every job the machine says it holds whose claim of this machine is no longer to be worked on, with the reason.
        /// <para>A listed job is answered when it is <see cref="DiGi.Node.Enums.NodeJobStatus.Canceled"/> (a "Stop now" ends a job that way, without a cancel request), when another claim finished it (<see cref="DiGi.Node.Enums.NodeJobReason.CompletedElsewhere"/>), or when another machine holds it now. A job whose claim this machine may still resume or deliver - interrupted, waiting again or expired - is not answered, and a listed claim the machine never made is ignored.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="nodeHeldJobs">The jobs the machine says it holds, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs to stop with their reasons; an empty list when there is none, or null when the table is missing or without a connection.</returns>
        public static async Task<List<DiGi.Node.Classes.NodeJobCancellation>?> NodeJobCancellationsAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, IEnumerable<DiGi.Node.Classes.NodeHeldJob>? nodeHeldJobs = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string status_Claimed = ((int)NodeJobStatus.Claimed).ToString(CultureInfo.InvariantCulture);
            string status_Running = ((int)NodeJobStatus.Running).ToString(CultureInfo.InvariantCulture);
            string status_CancelRequested = ((int)NodeJobStatus.CancelRequested).ToString(CultureInfo.InvariantCulture);
            string status_Interrupted = ((int)NodeJobStatus.Interrupted).ToString(CultureInfo.InvariantCulture);
            string status_Succeeded = ((int)NodeJobStatus.Succeeded).ToString(CultureInfo.InvariantCulture);
            string status_Failed = ((int)NodeJobStatus.Failed).ToString(CultureInfo.InvariantCulture);
            string status_Canceled = ((int)NodeJobStatus.Canceled).ToString(CultureInfo.InvariantCulture);
            string reason_CompletedElsewhere = ((int)NodeJobReason.CompletedElsewhere).ToString(CultureInfo.InvariantCulture);

            DiGi.Node.Classes.NodeHeldJob[] nodeHeldJobs_Temp = nodeHeldJobs is null ? [] : [.. nodeHeldJobs.Where(x => x is not null)];

            string commandText = $@"
                SELECT id, reason
                FROM {Constants.TableName.Job}
                WHERE claimed_node_id = @node_id AND status = {status_CancelRequested}
                UNION
                SELECT j.id, (CASE
                        WHEN j.status = {status_Succeeded} THEN {reason_CompletedElsewhere}
                        WHEN j.status IN ({status_CancelRequested}, {status_Canceled}) THEN j.reason
                        ELSE COALESCE(c.reason, 0) END)::smallint AS reason
                FROM unnest(@job_ids, @claim_ids) AS h (job_id, claim_id)
                JOIN {Constants.TableName.JobClaim} c ON c.id = h.claim_id AND c.job_id = h.job_id AND c.node_id = @node_id
                JOIN {Constants.TableName.Job} j ON j.id = c.job_id
                WHERE j.status = {status_Canceled}
                    OR (j.status = {status_Succeeded} AND j.claim_id IS DISTINCT FROM c.id)
                    OR (j.status IN ({status_Claimed}, {status_Running}, {status_CancelRequested}, {status_Interrupted}, {status_Failed}) AND j.claimed_node_id IS DISTINCT FROM @node_id);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeHeldJobs_Temp.Select(x => x.JobId).ToArray() });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeHeldJobs_Temp.Select(x => x.ClaimId).ToArray() });

            try
            {
                List<DiGi.Node.Classes.NodeJobCancellation> nodeJobCancellations = [];
                HashSet<Guid> jobIds = [];
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    // A job listed with two claims is named once.
                    Guid jobId = (Guid)npgsqlDataReader["id"];
                    if (jobIds.Add(jobId))
                    {
                        nodeJobCancellations.Add(new DiGi.Node.Classes.NodeJobCancellation(jobId, (NodeJobReason)(short)npgsqlDataReader["reason"]));
                    }
                }

                return nodeJobCancellations;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
