using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Disconnects every machine that has been unseen for too long (04 §2.1 rule 6): its key is unused, so the machine goes.
        /// <para>Each machine is removed with <see cref="RevokeNodeAsync"/> in its own transaction, which tells its owners and ends its jobs.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of machines disconnected, or -1 without a connection.</returns>
        public static async Task<int> RevokeUnusedNodeKeysAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            List<Guid> nodeIds = [];

            string commandText = $@"SELECT id FROM {Constants.TableName.Node} WHERE revoked_at IS NULL AND COALESCE(last_seen_at, created_at) <= now() - @max_age;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.UnusedKey });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeIds.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            int count = 0;
            foreach (Guid nodeId in nodeIds)
            {
                if (await npgsqlConnection.RevokeNodeAsync(nodeId, NodeEventType.NodeUnused, NodeEventSeverity.Notice, NodeEventActor.System, NodeJobReason.NodeDeleted, commandTimeout, cancellationToken) == true)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
