using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The in-process signal that answers a held heartbeat at once (04 §3.3, D39): inserting a job, a cancel, a changed serial or a removed machine wakes the machines it concerns, so a job waits about a second for its machine instead of a poll interval. A changed minimum version or kill switch of <c>Node.json</c> wakes nobody: the heartbeat reads it again when its hold ends.
    /// <para>One process hosts the extension today (D39); if it ever runs as several, this signal moves to PostgreSQL <c>LISTEN/NOTIFY</c>. A restart only makes the trays ask again.</para>
    /// </summary>
    public class NodeHeartbeatSignal
    {
        private readonly ConcurrentDictionary<Guid, TaskCompletionSource<bool>> waiters_ByNode = [];

        /// <summary>
        /// Registers the waiter of a heartbeat, before the heartbeat reads what there is to say: a wake that arrives between that read and the wait is then kept by the waiter instead of being lost.
        /// <para>A machine has one waiter. A second heartbeat of the same machine takes its place, and the one it replaced is completed with false, so it answers instead of being held with nobody able to wake it.</para>
        /// </summary>
        /// <param name="nodeId">The machine whose heartbeat is held.</param>
        /// <returns>The waiter, to give to <see cref="WaitAsync"/> and afterwards to <see cref="Unregister"/>.</returns>
        public TaskCompletionSource<bool> Register(Guid nodeId)
        {
            TaskCompletionSource<bool> result = new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (nodeId == Guid.Empty)
            {
                result.TrySetResult(false);
                return result;
            }

            TaskCompletionSource<bool>? taskCompletionSource_Replaced = null;
            waiters_ByNode.AddOrUpdate(nodeId, result, (_, x) =>
            {
                taskCompletionSource_Replaced = x;
                return result;
            });

            taskCompletionSource_Replaced?.TrySetResult(false);

            return result;
        }

        /// <summary>
        /// Holds the caller until something wakes its waiter or the wait runs out.
        /// </summary>
        /// <param name="taskCompletionSource">The waiter <see cref="Register"/> gave.</param>
        /// <param name="maxWait">The longest time to hold it, <see cref="TimeSpan.Zero"/> to not hold at all.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>True when the machine was woken; false when the wait ran out or was zero, or a newer heartbeat took its place.</returns>
        public static async Task<bool> WaitAsync(TaskCompletionSource<bool> taskCompletionSource, TimeSpan maxWait, CancellationToken cancellationToken = default)
        {
            if (taskCompletionSource is null || maxWait <= TimeSpan.Zero)
            {
                return false;
            }

            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(maxWait);
            try
            {
                return await taskCompletionSource.Task.WaitAsync(cancellationTokenSource.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // The wait ran out.
                return false;
            }
        }

        /// <summary>
        /// Removes the waiter of a heartbeat that is answered. A newer waiter of the same machine stays.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="taskCompletionSource">The waiter <see cref="Register"/> gave.</param>
        public void Unregister(Guid nodeId, TaskCompletionSource<bool> taskCompletionSource)
        {
            waiters_ByNode.TryRemove(new KeyValuePair<Guid, TaskCompletionSource<bool>>(nodeId, taskCompletionSource));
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
