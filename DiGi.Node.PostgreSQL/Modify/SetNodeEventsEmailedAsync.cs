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
        /// Records that the mail sender took these events, so they are not handed to it again (D40).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="ids">The events the sender took.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events marked, or -1 without a connection.</returns>
        public static async Task<int> SetNodeEventsEmailedAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<Guid>? ids, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            Guid[] ids_Temp = ids?.ToArray() ?? [];
            if (ids_Temp.Length == 0)
            {
                return 0;
            }

            await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Event} SET emailed_at = now() WHERE id = ANY (@ids) AND emailed_at IS NULL;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = ids_Temp });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
