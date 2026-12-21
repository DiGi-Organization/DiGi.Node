using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the job of the account from <c>node.job</c>; an account reads only its own jobs.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The identifier of the job.</param>
        /// <param name="userId">The identifier of the account that owns the job.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The <see cref="DiGi.Node.Classes.NodeJob"/>, or null when there is none, when the account does not own it, or when the table is missing.</returns>
        public static async Task<DiGi.Node.Classes.NodeJob?> NodeJobAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int userId, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT *, now() AS now FROM {Constants.TableName.Job} WHERE id = @id AND user_id = @user_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.AddWithValue("@id", jobId);
            npgsqlCommand.Parameters.AddWithValue("@user_id", userId);

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                if (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return npgsqlDataReader.NodeJob(new DateTimeOffset((DateTime)npgsqlDataReader["now"]), graceEndsAt);
                }

                return null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}