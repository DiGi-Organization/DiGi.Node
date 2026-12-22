using DiGi.Node.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node
{
    /// <summary>
    /// Provides the read-only rules of DiGi Node.
    /// </summary>
    public static partial class Query
    {
        /// <summary>
        /// Derives the status of a machine. The first rule that matches wins, in the order of the values of <see cref="Enums.NodeStatus"/>. The result is never stored, so a dead node cannot stay "green".
        /// <para>A sandbox check without a result counts as failed, because such a machine gets no jobs. A machine that installs an update counts as busy, because it claims nothing.</para>
        /// <para>A machine that runs jobs and has room for another reads <see cref="Enums.NodeStatus.Available"/>: whether there is room is the node's own answer, which it gives as its state.</para>
        /// </summary>
        /// <param name="node">The machine.</param>
        /// <param name="nodeJobs">The jobs of the machine; jobs of other machines are ignored.</param>
        /// <param name="nodeStatusOptions">The server values, or null for the defaults.</param>
        /// <param name="heartbeatHeld">The answer whether the server holds a heartbeat of the machine open now, which counts as hearing from it now.</param>
        /// <param name="now">The current time.</param>
        /// <returns>The status, or <see cref="Enums.NodeStatus.Undefined"/> when there is no machine.</returns>
        public static Enums.NodeStatus NodeStatus(this Classes.Node? node, IEnumerable<NodeJob>? nodeJobs, NodeStatusOptions? nodeStatusOptions, bool heartbeatHeld, DateTimeOffset now)
        {
            if (node is null)
            {
                return Enums.NodeStatus.Undefined;
            }

            if (node.RevokedAt is not null)
            {
                return Enums.NodeStatus.Removed;
            }

            if (node.LastSeenAt is not DateTimeOffset lastSeenAt)
            {
                return Enums.NodeStatus.Pending;
            }

            NodeStatusOptions nodeStatusOptions_Temp = nodeStatusOptions ?? new NodeStatusOptions();

            if (!IsVersionSupported(node.AppVersion, nodeStatusOptions_Temp.MinimumVersion))
            {
                return Enums.NodeStatus.UpdateRequired;
            }

            if (node.Specification?.OsBuild is not int osBuild || osBuild < (nodeStatusOptions_Temp.MinimumWindowsBuild ?? 0))
            {
                return Enums.NodeStatus.WindowsTooOld;
            }

            if (node.SandboxOk != true)
            {
                return Enums.NodeStatus.SandboxCheckFailed;
            }

            DateTimeOffset? graceEndsAt = nodeStatusOptions_Temp.ServerStartedAt?.AddSeconds(nodeStatusOptions_Temp.StartGraceSeconds);

            if (!heartbeatHeld && now < graceEndsAt && lastSeenAt < nodeStatusOptions_Temp.ServerStartedAt)
            {
                return Enums.NodeStatus.CheckingConnection;
            }

            bool holdsActiveJob = false;
            bool holdsInterruptedJob = false;
            if (nodeJobs is not null)
            {
                foreach (NodeJob nodeJob in nodeJobs)
                {
                    if (nodeJob is null || nodeJob.ClaimedNodeId != node.Id)
                    {
                        continue;
                    }

                    switch (nodeJob.NodeJobStatus(now, nodeStatusOptions_Temp.LeaseSeconds, graceEndsAt))
                    {
                        case Enums.NodeJobStatus.Claimed:
                        case Enums.NodeJobStatus.Running:
                        case Enums.NodeJobStatus.CancelRequested:
                            holdsActiveJob = true;
                            break;

                        case Enums.NodeJobStatus.Interrupted:
                            holdsInterruptedJob = true;
                            break;
                    }
                }
            }

            double silentSeconds = heartbeatHeld ? 0 : (now - lastSeenAt).TotalSeconds;

            if (silentSeconds > nodeStatusOptions_Temp.MaxWaitSeconds + (3.0 * nodeStatusOptions_Temp.NextHeartbeatSeconds))
            {
                return holdsInterruptedJob ? Enums.NodeStatus.UnavailableJobWaiting : Enums.NodeStatus.Unavailable;
            }

            if (node.State == Enums.NodeState.Paused)
            {
                return Enums.NodeStatus.Paused;
            }

            if (holdsActiveJob && silentSeconds > 2.0 * nodeStatusOptions_Temp.NextHeartbeatSeconds)
            {
                return Enums.NodeStatus.BusyConnectionDelayed;
            }

            // A held job alone does not make a machine busy: the node reports Busy itself when it takes nothing more (04 §3).
            if (node.State == Enums.NodeState.Busy || node.State == Enums.NodeState.Updating)
            {
                return Enums.NodeStatus.Busy;
            }

            return Enums.NodeStatus.Available;
        }
    }
}
