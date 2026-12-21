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
        /// Gets a job and locks its row until the transaction ends, so two changes of one job run one after the other.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The job with its stored status, or null when there is none.</returns>
        public static async Task<DiGi.Node.Classes.NodeJob?> NodeJobForUpdateAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT * FROM {Constants.TableName.Job} WHERE id = @id FOR UPDATE;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            return await npgsqlDataReader.ReadAsync(cancellationToken) ? npgsqlDataReader.NodeJob() : null;
        }
    }
}
