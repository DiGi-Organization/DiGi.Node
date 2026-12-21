using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Raises an operator alarm and tells the accounts given, in one transaction; an alarm that is open under the same key is not raised again.
        /// </summary>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        /// <param name="nodeEventSeverity">How important the alarm is.</param>
        /// <param name="data">The data of the alarm: <c>alarm</c> (its text) and the names it is about, never a job's input, result or log.</param>
        /// <param name="nodeUsers">The accounts that are told, the operators; null or empty for none.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request and the number of events written; <see cref="NodeTransitionOutcome.Undefined"/> without a connection.</returns>
        public async Task<NodeAlarmRaiseResult> RaiseNodeAlarmAsync(string? key, NodeEventSeverity nodeEventSeverity, JsonObject? data, IEnumerable<NodeUser>? nodeUsers = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeAlarmRaiseResult(NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(npgsqlConnection, key, nodeEventSeverity, data, nodeUsers, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Ends the open alarm of a key, so that it may be raised again.
        /// </summary>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of alarms that were ended, 0 or 1; -1 without a connection.</returns>
        public async Task<int> CloseNodeAlarmAsync(string? key, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(npgsqlConnection, key, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the alarms of the operator: the open ones and those that were over within the last 90 days.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The alarms, the newest raised first; null without a connection.</returns>
        public async Task<List<NodeAlarm>?> NodeAlarmsAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAlarmsAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }
    }
}
