using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Wakes the held heartbeats of several machines after a delay: the machines a head start kept out of a job are woken when it ends (04 §3.4).
        /// <para>Kept in memory only: a restart that loses the wake costs one poll, as the next heartbeat finds the job.</para>
        /// </summary>
        /// <param name="nodeHeartbeatSignal">The signal of the held heartbeats.</param>
        /// <param name="nodeIds">The machines to wake.</param>
        /// <param name="delay">How long to wait first.</param>
        /// <param name="timeProvider">The clock the delay is measured by.</param>
        /// <param name="cancellationToken">The token that drops the wake.</param>
        /// <returns>A task that completes when the machines are woken.</returns>
        public static async Task WakeAfterAsync(this NodeHeartbeatSignal? nodeHeartbeatSignal, IReadOnlyList<Guid>? nodeIds, TimeSpan delay, TimeProvider? timeProvider = null, CancellationToken cancellationToken = default)
        {
            if (nodeHeartbeatSignal is null || nodeIds is null || nodeIds.Count == 0)
            {
                return;
            }

            await Task.Delay(delay, timeProvider ?? TimeProvider.System, cancellationToken);

            foreach (Guid nodeId in nodeIds)
            {
                nodeHeartbeatSignal.Wake(nodeId);
            }
        }
    }
}
