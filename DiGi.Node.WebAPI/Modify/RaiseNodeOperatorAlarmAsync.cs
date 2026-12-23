using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Raises an operator alarm (17 §3.6, D92) and tells the accounts of <c>OperatorUserIds</c> in the bell. It is raised once and again only after it was over; with no operator accounts the alarm is stored and only the server log tells it.
        /// <para>It never fails the caller: an alarm that could not be written, because the database or the accounts do not answer, is logged and answers false. A request that raises an alarm should not wait for it, so the callers start it in the background.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="userDirectory">The accounts of the platform, to copy the address of an operator into its event; null on a host without the user extension, and the event is then written without the copy.</param>
        /// <param name="operatorUserIds">The accounts that are told, <c>OperatorUserIds</c> of <c>Node.json</c>; null or empty for nobody.</param>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        /// <param name="nodeEventSeverity">How important the alarm is.</param>
        /// <param name="data">The data of the alarm: <c>alarm</c> (its text) and the name of the machine or step, never a job's input, result or log, and no secret.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the alarm was raised now; false when it is open already, when its data is not allowed, or when it could not be written.</returns>
        public static async Task<bool> RaiseNodeOperatorAlarmAsync(this NodePostgreSQLConverter? nodePostgreSQLConverter, IUserDirectory? userDirectory, IEnumerable<int>? operatorUserIds, string? key, NodeEventSeverity nodeEventSeverity, JsonObject? data, CancellationToken cancellationToken = default)
        {
            if (nodePostgreSQLConverter is null)
            {
                return false;
            }

            try
            {
                List<NodeUser> nodeUsers = [];
                foreach (int userId in (operatorUserIds ?? []).Distinct())
                {
                    NodeUserResult? nodeUserResult = userDirectory is null ? null : await userDirectory.TryGetUserAsync(userId, cancellationToken: cancellationToken);

                    // An account that cannot be read still gets its event: the copy of its address is for display only.
                    nodeUsers.Add(nodeUserResult?.NodeUser ?? new NodeUser(userId, null));
                }

                NodeAlarmRaiseResult nodeAlarmRaiseResult = await nodePostgreSQLConverter.RaiseNodeAlarmAsync(key, nodeEventSeverity, data, nodeUsers, cancellationToken: cancellationToken);
                if (nodeAlarmRaiseResult.Outcome is NodeTransitionOutcome.Undefined or NodeTransitionOutcome.Invalid)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the operator alarm {Key} could not be written ({Outcome}).", nameof(RaiseNodeOperatorAlarmAsync), key ?? string.Empty, nodeAlarmRaiseResult.Outcome.ToString());
                }

                return nodeAlarmRaiseResult.Outcome == NodeTransitionOutcome.Done;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the operator alarm {Key} could not be written: {Exception}", nameof(RaiseNodeOperatorAlarmAsync), key ?? string.Empty, exception.GetType().Name);
                return false;
            }
        }
    }
}
