using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Raises an operator alarm (17 §3.6, D92): it is stored once and told to each account in <paramref name="nodeUsers"/>, in the same transaction, as an event of type <see cref="NodeEventType.OperatorAlarm"/> in the category Operator.
        /// <para>An alarm is raised once and again only after it was over: while an alarm with the same key is open nothing is stored and nobody is told again, and <see cref="CloseNodeAlarmAsync"/> ends it. Without accounts the alarm is stored and only the server log tells it.</para>
        /// <para>The data is checked by <see cref="DiGi.Node.Query.IsNodeAlarmData"/>: the text of the alarm and the name of the machine or step, never a job's input, result or log, and no secret.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>; at most 100 characters.</param>
        /// <param name="nodeEventSeverity">How important the alarm is, shown in the bell.</param>
        /// <param name="data">The data of the alarm: <c>alarm</c> (its text) and the names it is about.</param>
        /// <param name="nodeUsers">The accounts that are told, the operators; null or empty for none. An account that is listed twice is told once.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the number of events written.</returns>
        public static async Task<NodeAlarmRaiseResult> RaiseNodeAlarmAsync(this NpgsqlConnection? npgsqlConnection, string? key, NodeEventSeverity nodeEventSeverity, JsonObject? data, IEnumerable<NodeUser>? nodeUsers = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeAlarmRaiseResult(NodeTransitionOutcome.Undefined);
            }

            if (string.IsNullOrWhiteSpace(key) || key.Length > 100 || nodeEventSeverity is NodeEventSeverity.Undefined || !System.Enum.IsDefined(nodeEventSeverity) || !data.IsNodeAlarmData())
            {
                return new NodeAlarmRaiseResult(NodeTransitionOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeAlarmRaiseResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // The unique index on the open alarms decides: a second raise at the same time waits for the first and then stores nothing.
            string commandText = $@"
                INSERT INTO {Constants.TableName.Alarm} (id, key, severity, data)
                VALUES (gen_random_uuid(), @key, @severity, @data)
                ON CONFLICT (key) WHERE over_at IS NULL DO NOTHING;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("key", NpgsqlDbType.Text) { Value = key });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)nodeEventSeverity });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("data", NpgsqlDbType.Jsonb) { Value = data!.ToJsonString() });

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    return new NodeAlarmRaiseResult(NodeTransitionOutcome.Repeated);
                }
            }

            int eventCount = 0;
            foreach (NodeUser nodeUser in (nodeUsers ?? []).Where(x => x is not null).GroupBy(x => x.UserId).Select(x => x.First()))
            {
                if (await npgsqlConnection.InsertNodeEventAsync(nodeUser, NodeEventType.OperatorAlarm, nodeEventSeverity, NodeEventActor.System, data, commandTimeout, cancellationToken))
                {
                    eventCount++;
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: operator alarm {Key} ({Severity}) raised, {Count} accounts told", nameof(RaiseNodeAlarmAsync), key!, nodeEventSeverity.ToString(), eventCount);

            return new NodeAlarmRaiseResult(NodeTransitionOutcome.Done, eventCount);
        }
    }
}
