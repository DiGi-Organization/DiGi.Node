using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads what the last ended claim of a job really used (25 §1), for the details of the job. The caller has checked that the job is the account's own.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The measures, or null when no claim reported one, when the table is missing, or without a connection. An unknown value is null, never 0.</returns>
        public static async Task<NodeJobMeasures?> NodeJobMeasuresAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobId == Guid.Empty)
            {
                return null;
            }

            string commandText = $@"
                SELECT peak_memory_mib, cpu_seconds, run_seconds, input_bytes, output_bytes, granted_threads, speed_single, units
                FROM {Constants.TableName.JobClaim}
                WHERE job_id = @job_id AND ended_at IS NOT NULL
                  AND COALESCE(peak_memory_mib::text, cpu_seconds::text, run_seconds::text, input_bytes::text, output_bytes::text) IS NOT NULL
                ORDER BY ended_at DESC
                LIMIT 1;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                return await npgsqlDataReader.ReadAsync(cancellationToken)
                    ? new NodeJobMeasures(
                        npgsqlDataReader["peak_memory_mib"] as int?,
                        npgsqlDataReader["cpu_seconds"] as double?,
                        npgsqlDataReader["run_seconds"] as double?,
                        npgsqlDataReader["input_bytes"] as long?,
                        npgsqlDataReader["output_bytes"] as long?,
                        npgsqlDataReader["granted_threads"] as int?,
                        npgsqlDataReader["speed_single"] as int?,
                        npgsqlDataReader["units"] as long?)
                    : null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
