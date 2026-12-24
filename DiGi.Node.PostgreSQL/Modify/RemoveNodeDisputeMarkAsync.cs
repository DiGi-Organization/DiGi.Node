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
        /// Removes the dispute mark of a machine with its job and evidence and keeps the time of the mark in <c>disputed_history</c>, from which the marks within <see cref="DiGi.Node.Constants.Duration.DisputeWindow"/> are counted (07 §6). Times older than that window before this mark are dropped. It is called inside the transaction that holds the row of the machine.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when a mark was removed, false when there is none or no connection.</returns>
        public static async Task<bool> RemoveNodeDisputeMarkAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Node}
                SET disputed_history = ARRAY(SELECT t FROM unnest(array_append(disputed_history, disputed_at)) AS t WHERE t >= disputed_at - @window ORDER BY t),
                    disputed_at = NULL, disputed_job_id = NULL, disputed_evidence = NULL
                WHERE id = @id AND disputed_at IS NOT NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("window", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.DisputeWindow });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
