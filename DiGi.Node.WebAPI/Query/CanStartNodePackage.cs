using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether one of the machines could start a script: it is one the choice of machine names, the script is allowed on it and fits it, and it is not offline, paused or below the minimum version or Windows build. A busy machine counts, because its job waits for its turn.
        /// </summary>
        /// <param name="nodeUserMachineResults">The machines the account can use.</param>
        /// <param name="packageManifest">The manifest of the script.</param>
        /// <param name="nodeJobTarget">The choice of machine.</param>
        /// <param name="nodeId">The named machine, or null.</param>
        /// <param name="allowedNodeIds">The machines the job may run on, or null for any.</param>
        /// <param name="nodeStatusOptions">What the status of a machine depends on.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="dateTimeOffset">The time now.</param>
        /// <returns>True when a machine could start it.</returns>
        public static bool CanStartNodePackage(
            this IEnumerable<NodeUserMachineResult> nodeUserMachineResults,
            PackageManifest? packageManifest,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            List<Guid>? allowedNodeIds,
            NodeStatusOptions nodeStatusOptions,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            DateTimeOffset dateTimeOffset)
        {
            return nodeUserMachineResults.Any(x =>
                (nodeJobTarget != NodeJobTarget.Node || x.Node.Id == nodeId)
                && (nodeJobTarget != NodeJobTarget.OwnNodes || x.Role == NodeAccessRole.Owner)
                && (allowedNodeIds is null || allowedNodeIds.Contains(x.Node.Id))
                && x.IsNodePackageAllowed(packageManifest)
                && x.NodeFitResult(packageManifest).NodeFit != NodeFit.DoesNotFit
                && DiGi.Node.Query.NodeStatus(x.Node, x.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(x.Node.Id), dateTimeOffset) is NodeStatus.Available or NodeStatus.Busy or NodeStatus.BusyConnectionDelayed or NodeStatus.CheckingConnection);
        }
    }
}
