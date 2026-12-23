using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Gets the activity feed of one account (17 §7.3): its own events, newest first, those newer than a cursor or older than one, narrowed by machine, job and category.
        /// <para>The cursor is the serial of an event, the microseconds since the epoch of its time, the same number the heartbeat answers as <c>eventSerial</c>. The feed is the account's own rows, so another account's events never appear whatever the filters say.</para>
        /// <para>Older events are paged with <paramref name="before"/>: the <c>OlderCursor</c> of a page lists the events that follow its last one, newest first, with the same filters.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account that is told.</param>
        /// <param name="after">The serial after which events are read, or null for the newest ones.</param>
        /// <param name="take">How many events at most, between 1 and the limit of <see cref="DiGi.Node.Constants.Limit.MaxTake"/>.</param>
        /// <param name="nodeId">The machine the events are about, or null for every one.</param>
        /// <param name="jobId">The job the events are about, or null for every one.</param>
        /// <param name="nodeEventCategory">The category of the events, or null for every one.</param>
        /// <param name="excludeSecurity">True to leave out the events of severity Security, which a personal access token never gets (04 §6.1, D115).</param>
        /// <param name="before">The <c>OlderCursor</c> of a page, to read the events that are older than it, or null for no upper end. A text that is no cursor reads nothing.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The events with the cursor to continue from: the serial of the newest event read, or the given serial, or 0, when there was none; with them the cursor of the older events, or null when there are none. An empty result when the table is missing; null without a connection.</returns>
        public static async Task<NodeEventsResult?> NodeUserEventsAsync(
            this NpgsqlConnection? npgsqlConnection,
            int userId,
            long? after = null,
            int take = DiGi.Node.Constants.Limit.DefaultTake,
            Guid? nodeId = null,
            Guid? jobId = null,
            NodeEventCategory? nodeEventCategory = null,
            bool excludeSecurity = false,
            string? before = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            DateTimeOffset createdAt_Before = default;
            Guid id_Before = Guid.Empty;
            if (before is not null && !DiGi.Node.Query.TryNodeEventCursor(before, out createdAt_Before, out id_Before))
            {
                return new NodeEventsResult([], (after ?? 0).ToString(CultureInfo.InvariantCulture));
            }

            // The category is not stored: it follows from the type and the severity, so the rows of a category are the pairs that map to it.
            int[]? keys = null;
            if (nodeEventCategory is not null)
            {
                List<int> keys_Category = [];
                foreach (NodeEventType nodeEventType in Enum.GetValues<NodeEventType>())
                {
                    foreach (NodeEventSeverity nodeEventSeverity in Enum.GetValues<NodeEventSeverity>())
                    {
                        if (DiGi.Node.Query.NodeEventCategory(nodeEventType, nodeEventSeverity) == nodeEventCategory)
                        {
                            keys_Category.Add(((int)nodeEventType * 10) + (int)nodeEventSeverity);
                        }
                    }
                }

                keys = [.. keys_Category];
            }

            string commandText = $@"
                SELECT id, type, severity, actor, node_id, job_id, workflow_id, data::text AS data_text, created_at, read_at, resolved_at
                FROM {Constants.TableName.Event}
                WHERE recipient_user_id = @user_id
                    AND (@after IS NULL OR (extract(epoch FROM created_at) * 1000000)::bigint > @after)
                    AND (@before_at IS NULL OR (created_at <= @before_at AND (created_at < @before_at OR id > @before_id)))
                    AND (@node_id IS NULL OR node_id = @node_id)
                    AND (@job_id IS NULL OR job_id = @job_id)
                    AND (@keys IS NULL OR (type * 10 + severity) = ANY (@keys))
                    AND (NOT @exclude_security OR severity <> @security)
                ORDER BY created_at DESC, id
                LIMIT @take;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("after", NpgsqlDbType.Bigint) { Value = (object?)after ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("before_at", NpgsqlDbType.TimestampTz) { Value = before is null ? DBNull.Value : createdAt_Before });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("before_id", NpgsqlDbType.Uuid) { Value = id_Before });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = (object?)jobId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("keys", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)keys ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("exclude_security", NpgsqlDbType.Boolean) { Value = excludeSecurity });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("security", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Security });

            // One row more than asked tells whether there are older events.
            int count = Math.Clamp(take, 1, DiGi.Node.Constants.Limit.MaxTake);
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("take", NpgsqlDbType.Integer) { Value = count + 1 });

            try
            {
                List<NodeEvent> nodeEvents = [];
                long? serial = null;
                string? olderCursor = null;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    NodeEvent? nodeEvent = npgsqlDataReader.NodeEvent();
                    if (nodeEvent is null)
                    {
                        continue;
                    }

                    if (nodeEvents.Count == count)
                    {
                        // There is an older one, so the last event of the page is where the next page starts.
                        NodeEvent nodeEvent_Last = nodeEvents[nodeEvents.Count - 1];
                        olderCursor = DiGi.Node.Query.NodeEventCursor(DiGi.Node.Query.NodeEventSerial(nodeEvent_Last.CreatedAt)!.Value, nodeEvent_Last.Id);
                        break;
                    }

                    // The rows are newest first, so the first one holds the cursor.
                    serial ??= DiGi.Node.Query.NodeEventSerial(nodeEvent.CreatedAt);
                    nodeEvents.Add(nodeEvent);
                }

                return new NodeEventsResult(nodeEvents, (serial ?? after ?? 0).ToString(CultureInfo.InvariantCulture), olderCursor);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return new NodeEventsResult([], (after ?? 0).ToString(CultureInfo.InvariantCulture));
            }
        }
    }
}
