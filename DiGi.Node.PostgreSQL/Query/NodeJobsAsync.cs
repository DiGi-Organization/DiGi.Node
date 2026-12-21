using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the jobs of one account, newest first.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="count">The maximum number of jobs to read.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read.</returns>
        public static async Task<List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(this NpgsqlConnection? npgsqlConnection, int userId, int count = 100, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT *, now() AS now FROM {Constants.TableName.Job} WHERE user_id = @user_id ORDER BY created_at DESC, id LIMIT @count;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.AddWithValue("user_id", userId);
            npgsqlCommand.Parameters.AddWithValue("count", count);

            try
            {
                List<DiGi.Node.Classes.NodeJob> nodeJobs = [];

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DiGi.Node.Classes.NodeJob? nodeJob = npgsqlDataReader.NodeJob(new DateTimeOffset((DateTime)npgsqlDataReader["now"]), graceEndsAt);

                    if (nodeJob is not null)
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