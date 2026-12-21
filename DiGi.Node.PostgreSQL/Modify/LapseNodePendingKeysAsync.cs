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
        /// Clears the pending key of every machine whose waiting has lapsed (04 §2.1 rule 6). No event is recorded.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of machines whose pending key was cleared, or -1 without a connection.</returns>
        public static async Task<int> LapseNodePendingKeysAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Node}
                SET pending_public_key = NULL, pending_key_kind = NULL, pending_since = NULL
                WHERE pending_since IS NOT NULL AND pending_since <= now() - @max_age;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.PendingKey });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
