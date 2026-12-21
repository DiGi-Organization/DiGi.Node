using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The in-process signal that answers a held heartbeat at once (04 §3.3, D39): inserting a job, a cancel, a changed serial or a new minimum version wakes the machines it concerns, so a job waits about a second for its machine instead of a poll interval.
    /// <para>One process hosts the extension today (D39); if it ever runs as several, this signal moves to PostgreSQL <c>LISTEN/NOTIFY</c>. A restart only makes the trays ask again.</para>
    /// </summary>
    public class NodeHeartbeatSignal
    {
        private readonly ConcurrentDictionary<Guid, TaskCompletionSource<bool>> waiters_ByNode = [];

        /// <summary>
        /// Holds the caller until something wakes the machine or the wait runs out.
        /// </summary>
        /// <param name="nodeId">The machine whose heartbeat is held.</param>
        /// <param name="maxWait">The longest time to hold it, <see cref="TimeSpan.Zero"/> to not hold at all.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>True when the machine was woken; false when the wait ran out or was zero.</returns>
        public async Task<bool> WaitAsync(Guid nodeId, TimeSpan maxWait, CancellationToken cancellationToken = default)
        {
            if (nodeId == Guid.Empty || maxWait <= TimeSpan.Zero)
            {
                return false;
            }

            TaskCompletionSource<bool> taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
            waiters_ByNode[nodeId] = taskCompletionSource;

            try
            {
                using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cancellationTokenSource.CancelAfter(maxWait);
                try
                {
                    return await taskCompletionSource.Task.WaitAsync(cancellationTokenSource.Token);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    // The wait ran out; the heartbeat answers as it would have at once.
                    return false;
                }
            }
            finally
            {
                waiters_ByNode.TryRemove(new KeyValuePair<Guid, TaskCompletionSource<bool>>(nodeId, taskCompletionSource));
            }
        }

        /// <summary>
        /// Wakes the held heartbeat of one machine, if there is one. A wake that finds nobody is not kept: the next heartbeat of the machine finds the state itself.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        public void Wake(Guid nodeId)
        {
            if (nodeId != Guid.Empty && waiters_ByNode.TryGetValue(nodeId, out TaskCompletionSource<bool>? taskCompletionSource))
            {
                taskCompletionSource.TrySetResult(true);
            }
        }

        /// <summary>
        /// Wakes every held heartbeat: a new minimum version, a stop of everything or a server-wide change concerns every machine.
        /// </summary>
        public void WakeAll()
        {
            foreach (KeyValuePair<Guid, TaskCompletionSource<bool>> pair in waiters_ByNode)
            {
                pair.Value.TrySetResult(true);
            }
        }

        /// <summary>
        /// Says whether a heartbeat of the machine is held open now, which counts as hearing from it (04 §3, the derived status).
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <returns>True while a heartbeat is held.</returns>
        public bool IsHeld(Guid nodeId)
        {
            return nodeId != Guid.Empty && waiters_ByNode.ContainsKey(nodeId);
        }
    }
}
