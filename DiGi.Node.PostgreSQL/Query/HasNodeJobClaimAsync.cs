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
        /// Says whether a machine made the given claim of a job, so a route can tell a lease it lost (409) from somebody else's job (404).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="claimId">The claim.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the history of the job holds that claim of that machine; false when not, when an identifier is empty, when the table is missing, or without a connection.</returns>
        public static async Task<bool> HasNodeJobClaimAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, Guid nodeId, Guid claimId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobId == Guid.Empty || nodeId == Guid.Empty || claimId == Guid.Empty)
            {
                return false;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.JobClaim} WHERE id = @claim_id AND job_id = @job_id AND node_id = @node_id);", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return false;
            }
        }
    }
}
