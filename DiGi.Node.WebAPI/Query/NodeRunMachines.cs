using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the free machines an estimate counts for a step: those of the target that may run its package, fit it and are available now; busy and paused ones do not count (25 §3.2).
        /// </summary>
        /// <param name="nodeUserMachineResults">The machines of the account.</param>
        /// <param name="packageManifest">The package of the step.</param>
        /// <param name="nodeJobTarget">Which machines may run it.</param>
        /// <param name="nodeId">The named machine, or null for a wider target.</param>
        /// <param name="nodeStatusOptions">The values the status of a machine is read with.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="dateTimeOffset">The time now.</param>
        /// <returns>The machines with what each does with jobs of the step.</returns>
        public static List<NodeRunMachine> NodeRunMachines(this IEnumerable<NodeUserMachineResult>? nodeUserMachineResults, PackageManifest? packageManifest, NodeJobTarget nodeJobTarget, Guid? nodeId, NodeStatusOptions nodeStatusOptions, NodeHeartbeatSignal nodeHeartbeatSignal, DateTimeOffset dateTimeOffset)
        {
            List<NodeRunMachine> result = [];
            foreach (NodeUserMachineResult nodeUserMachineResult in nodeUserMachineResults ?? [])
            {
                DiGi.Node.Classes.Node node = nodeUserMachineResult.Node;
                if ((nodeJobTarget == NodeJobTarget.Node && node.Id != nodeId) || (nodeJobTarget == NodeJobTarget.OwnNodes && nodeUserMachineResult.Role != NodeAccessRole.Owner)
                    || !nodeUserMachineResult.IsNodePackageAllowed(packageManifest)
                    || nodeUserMachineResult.NodeFitResult(packageManifest).NodeFit is not (NodeFit.Fits or NodeFit.BelowRecommended)
                    || DiGi.Node.Query.NodeStatus(node, nodeUserMachineResult.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(node.Id), dateTimeOffset) != NodeStatus.Available)
                {
                    continue;
                }

                if (DiGi.Node.Create.NodeRunMachine(node.DisplayName ?? node.MachineName, node.Specification?.Benchmark?.SingleThread, node.Budget, packageManifest) is NodeRunMachine nodeRunMachine)
                {
                    result.Add(nodeRunMachine);
                }
            }

            return result;
        }
    }
}
