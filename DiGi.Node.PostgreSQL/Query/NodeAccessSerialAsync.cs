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
        /// Gets the serial of the access grants of the machine (04 §3): the microseconds since the epoch of the newest change of any grant of the machine, revoked ones included, so a revocation counts.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The serial, 0 when no grant was written yet; null when the table is missing or without a connection.</returns>
        public static async Task<long?> NodeAccessSerialAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT COALESCE((extract(epoch FROM max(GREATEST(invited_at, accepted_at, revoked_at, approved_at_node))) * 1000000)::bigint, 0) FROM {Constants.TableName.NodeAccess} WHERE node_id = @node_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as long?;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
