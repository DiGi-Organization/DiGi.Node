using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Removes every pairing request that waits for a machine, once the machine has its first session. It runs at the first session of a machine.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The machine created for these pairings.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of rows removed, or -1 without a connection.</returns>
        public static async Task<int> DeleteNodePairingsAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await using NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.Pairing} WHERE node_id = @node_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
