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
        /// Stores the live load a machine reports on its progress posts, which count as heartbeats (04 §3, 04 §3.5): the processor use of the whole machine and its free memory replace the stored values, and the machine is seen again.
        /// <para>Each report replaces the stored value, also with null, and there is no history (D108).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="cpuPercent">The processor use in percent, or null when it could not be read.</param>
        /// <param name="availableMemoryMiB">The free physical memory in MiB, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the machine was found and is not revoked, or null without a connection.</returns>
        public static async Task<bool?> UpdateNodeLiveLoadAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int? cpuPercent, int? availableMemoryMiB, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (nodeId == Guid.Empty)
            {
                return false;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($@"
                UPDATE {Constants.TableName.Node}
                SET cpu_percent = @cpu_percent, available_memory_mib = @available_memory_mib, last_seen_at = now()
                WHERE id = @id AND revoked_at IS NULL;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("cpu_percent", NpgsqlDbType.Smallint) { Value = (object?)(cpuPercent is >= 0 and <= 100 ? cpuPercent : null) ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("available_memory_mib", NpgsqlDbType.Integer) { Value = (object?)availableMemoryMiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
