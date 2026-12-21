using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Ends the open alarm of a key (17 §3.6, D92): the condition it told is over. The alarm stays in the list of the last 90 days, and the key may be raised again.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of alarms that were ended, 0 or 1; -1 without a connection, with a blank key or without the tables.</returns>
        public static async Task<int> CloseNodeAlarmAsync(this NpgsqlConnection? npgsqlConnection, string? key, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(key))
            {
                return -1;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return -1;
            }

            await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Alarm} SET over_at = now() WHERE key = @key AND over_at IS NULL;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key", NpgsqlDbType.Text) { Value = key });

            int count = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            if (count > 0)
            {
                Serilog.Modify.Log("{Method}: operator alarm {Key} is over", nameof(CloseNodeAlarmAsync), key!);
            }

            return count;
        }
    }
}
