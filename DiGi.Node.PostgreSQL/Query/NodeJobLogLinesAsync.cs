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
        /// Gets the last <paramref name="count"/> log lines of a job, oldest first. The caller checks that the job belongs to the account asking for it.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job whose log lines are read.</param>
        /// <param name="count">The number of log lines to read, at least 1.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The log lines, oldest first, or an empty list when the job is empty, when the input is unusable, when the table is missing, or without a connection.</returns>
        public static async Task<List<string>?> NodeJobLogLinesAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int count = 200, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (jobId == Guid.Empty || count < 1)
            {
                return [];
            }

            string commandText = $@"
                SELECT message
                FROM {Constants.TableName.JobLog}
                WHERE job_id = @job_id
                ORDER BY seq DESC
                LIMIT @count;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("count", NpgsqlDbType.Integer) { Value = count });

            List<string> nodeJobLogLines = [];

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeJobLogLines.Add((string)npgsqlDataReader["message"]);
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            nodeJobLogLines.Reverse();
            return nodeJobLogLines;
        }
    }
}