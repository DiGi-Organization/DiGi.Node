using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Marks events of one account as read (04 §6): the ones named by their ids, or every one written up to a time.
        /// <para>Only the account's own events are touched; an id that is not one of them is ignored, never reported. An event that is already read keeps the time it was read at. A decision is marked read like any event: it stays a banner until it is resolved, which is another change.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account that reads.</param>
        /// <param name="ids">The ids of the events to mark, or null.</param>
        /// <param name="upTo">The time up to which, inclusive, every event of the account is marked, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events that were marked, 0 when neither ids nor a time are given or the table is missing; -1 without a connection.</returns>
        public static async Task<int> MarkNodeEventsReadAsync(this NpgsqlConnection? npgsqlConnection, int userId, IEnumerable<Guid>? ids, DateTimeOffset? upTo, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            Guid[] ids_Array = ids?.Distinct().ToArray() ?? [];
            if (ids_Array.Length == 0 && upTo is null)
            {
                return 0;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Event}
                SET read_at = now()
                WHERE recipient_user_id = @user_id AND read_at IS NULL AND (id = ANY (@ids) OR (@up_to IS NOT NULL AND created_at <= @up_to));";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = ids_Array });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("up_to", NpgsqlDbType.TimestampTz) { Value = upTo is null ? DBNull.Value : upTo.Value.UtcDateTime });

            try
            {
                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return 0;
            }
        }
    }
}
