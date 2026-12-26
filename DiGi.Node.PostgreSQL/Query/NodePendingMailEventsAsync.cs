using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the events of the last 24 hours that no mail sender has taken yet and that may be mailed (severity Notice and above), per account, oldest first (17 §7.2). Older ones are never mailed, and neither is a decision that was answered first.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="limit">The most events read.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The accounts with their events, or null without a connection.</returns>
        public static async Task<List<(NodeUser NodeUser, List<NodeEvent> NodeEvents)>?> NodePendingMailEventsAsync(this NpgsqlConnection? npgsqlConnection, int limit = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT e.*, e.data::text AS data_text FROM {Constants.TableName.Event} e
                WHERE e.emailed_at IS NULL AND e.resolved_at IS NULL AND e.severity >= {((int)NodeEventSeverity.Notice).ToString(CultureInfo.InvariantCulture)} AND e.created_at > now() - interval '24 hours'
                ORDER BY e.created_at LIMIT @limit;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("limit", NpgsqlDbType.Integer) { Value = limit });

            List<(int UserId, string? Email, NodeEvent NodeEvent)> rows = [];
            await using (NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken))
            {
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    if (Create.NodeEvent(npgsqlDataReader) is NodeEvent nodeEvent)
                    {
                        rows.Add(((int)npgsqlDataReader["recipient_user_id"], npgsqlDataReader["recipient_email"] as string, nodeEvent));
                    }
                }
            }

            return [.. rows.GroupBy(x => x.UserId).Select(x => (new NodeUser(x.Key, x.Last().Email), x.Select(y => y.NodeEvent).ToList()))];
        }
    }
}
