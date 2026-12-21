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
        /// Gets the machine whose live claim holds a job now - one in <c>Claimed</c>, <c>Running</c> or <c>CancelRequested</c> - so a route can tell a job another machine is running (404, someone else's resource, 04 §1) from a state conflict (409: a wrong claim on one's own job, or a job that ended while the request travelled, 04 §4.3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine that holds the live claim, or null when the job is terminal, unclaimed, unknown, the table is missing, or without a connection.</returns>
        public static async Task<Guid?> NodeJobClaimNodeIdAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobId == Guid.Empty)
            {
                return null;
            }

            int status_Claimed = (int)DiGi.Node.Enums.NodeJobStatus.Claimed;
            int status_Running = (int)DiGi.Node.Enums.NodeJobStatus.Running;
            int status_CancelRequested = (int)DiGi.Node.Enums.NodeJobStatus.CancelRequested;

            await using NpgsqlCommand npgsqlCommand = new($"SELECT claimed_node_id FROM {Constants.TableName.Job} WHERE id = @id AND status IN ({status_Claimed}, {status_Running}, {status_CancelRequested});", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as Guid?;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
