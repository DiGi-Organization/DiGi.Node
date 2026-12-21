using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the alarms of the operator (17 §3.6, D92): the ones that are open, however old, and the ones that were over within the last 90 days, the newest raised first.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The alarms; an empty list when the table is missing; null without a connection.</returns>
        public static async Task<List<NodeAlarm>?> NodeAlarmsAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT key, severity, raised_at, over_at, data::text
                FROM {Constants.TableName.Alarm}
                WHERE over_at IS NULL OR over_at >= now() - make_interval(secs => @seconds)
                ORDER BY raised_at DESC, id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("seconds", NpgsqlDbType.Double) { Value = DiGi.Node.Constants.Duration.AlarmHistory.TotalSeconds });

            List<NodeAlarm> nodeAlarms = [];
            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeAlarms.Add(new NodeAlarm(
                        npgsqlDataReader.GetString(0),
                        (NodeEventSeverity)npgsqlDataReader.GetInt16(1),
                        npgsqlDataReader.GetFieldValue<DateTimeOffset>(2),
                        npgsqlDataReader.IsDBNull(3) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(3),
                        npgsqlDataReader.IsDBNull(4) ? null : npgsqlDataReader.GetString(4)));
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            return nodeAlarms;
        }
    }
}
