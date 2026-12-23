using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the events about one machine as its tray may show them (04 §3, 17 §7.3), oldest first, those after a cursor.
        /// <para>Only the events about that machine, told to its active owners (the owners of a machine sit at it); an event told to several owners at once is one event. The event carries its sentence, which is rendered from the data, but not the data itself, and not the read and resolved times, which belong to the account that is told. No other machine's event, no job input or result is in it. A page that is cut keeps every event of the serial it ends on, so the next page starts after it without losing one.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="after">The serial after which events are read, or null for all.</param>
        /// <param name="take">How many events at most, between 1 and the limit of <see cref="DiGi.Node.Constants.Limit.MaxTake"/>.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The events with the cursor to continue from: the serial of the last event of a full page, or else the newest serial of any event about the machine - the number the heartbeat answers - so a tray that has read the answer is not told again of events it may not see; an empty result when the table is missing; null without a connection.</returns>
        public static async Task<NodeEventsResult?> NodeMachineEventsAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, long? after = null, int take = DiGi.Node.Constants.Limit.DefaultTake, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            int take_Clamped = Math.Clamp(take, 1, DiGi.Node.Constants.Limit.MaxTake);

            // One statement, so the events, the end of the page and the newest serial come from the same snapshot. A row without an id is the answer for no event.
            string commandText = $@"
                WITH written AS (
                    SELECT e.id, e.type, e.severity, e.actor, e.node_id, e.job_id, e.workflow_id, e.created_at, e.data::text AS data_text, (extract(epoch FROM e.created_at) * 1000000)::bigint AS serial
                    FROM {Constants.TableName.Event} e
                    WHERE e.node_id = @node_id
                        AND EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = e.node_id AND a.user_id = e.recipient_user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL)
                ),
                base AS (
                    SELECT DISTINCT ON (w.type, w.created_at, w.job_id) w.*
                    FROM written w
                    WHERE @after IS NULL OR w.serial > @after
                    ORDER BY w.type, w.created_at, w.job_id, w.id
                ),
                bound AS (
                    SELECT COALESCE((SELECT serial FROM base ORDER BY serial, id OFFSET @take - 1 LIMIT 1), 9223372036854775807) AS serial
                ),
                meta AS (
                    SELECT COALESCE((SELECT max((extract(epoch FROM created_at) * 1000000)::bigint) FROM {Constants.TableName.Event} WHERE node_id = @node_id), 0) AS newest,
                        EXISTS (SELECT 1 FROM base WHERE serial > (SELECT serial FROM bound)) AS more
                )
                SELECT p.id, p.type, p.severity, p.actor, p.node_id, p.job_id, p.workflow_id, p.data_text, p.created_at, NULL::timestamptz AS read_at, NULL::timestamptz AS resolved_at, m.newest, m.more
                FROM meta m
                LEFT JOIN (SELECT * FROM base WHERE serial <= (SELECT serial FROM bound)) p ON true
                ORDER BY p.serial, p.id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("after", NpgsqlDbType.Bigint) { Value = (object?)after ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("take", NpgsqlDbType.Integer) { Value = take_Clamped });

            try
            {
                List<NodeEvent> nodeEvents = [];
                long newest = 0;
                bool more = false;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    newest = (long)npgsqlDataReader["newest"];
                    more = (bool)npgsqlDataReader["more"];

                    if (npgsqlDataReader["id"] is Guid && npgsqlDataReader.NodeEvent(true) is NodeEvent nodeEvent)
                    {
                        nodeEvents.Add(nodeEvent);
                    }
                }

                // A page that has more after it continues from its last event; the end of the events is the newest serial of the machine.
                long cursor = more && nodeEvents.Count > 0 ? DiGi.Node.Query.NodeEventSerial(nodeEvents[^1].CreatedAt) ?? newest : newest;

                return new NodeEventsResult(nodeEvents, cursor.ToString(CultureInfo.InvariantCulture));
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return new NodeEventsResult([], (after ?? 0).ToString(CultureInfo.InvariantCulture));
            }
        }
    }
}
