using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Tells the owner of each running workflow that has been stuck for ten minutes: none of its jobs is on a machine and no machine could start one (17 §3.5). It is told once, until the workflow moves again.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a database or readable settings.</returns>
        public static async Task<int> InsertNodeWorkflowStuckEventsAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeHeartbeatSignal nodeHeartbeatSignal, TimeProvider timeProvider, CancellationToken cancellationToken = default)
        {
            List<NodeWaitingWorkflowResult>? nodeWaitingWorkflowResults = await nodePostgreSQLConverter.NodeWaitingWorkflowResultsAsync(cancellationToken: cancellationToken);
            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            if (nodeWaitingWorkflowResults is null || nodeSettingResults is null)
            {
                return -1;
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);

            List<Guid> ids = [];
            Dictionary<Guid, NodePackage?> nodePackages = [];
            foreach (IGrouping<int, NodeWaitingWorkflowResult> grouping in nodeWaitingWorkflowResults.GroupBy(x => x.UserId))
            {
                List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(grouping.Key, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeUserMachineResults is null)
                {
                    return -1;
                }

                foreach (NodeWaitingWorkflowResult nodeWaitingWorkflowResult in grouping)
                {
                    bool canStart = false;
                    foreach (Guid packageId in nodeWaitingWorkflowResult.PackageIds)
                    {
                        if (!nodePackages.TryGetValue(packageId, out NodePackage? nodePackage))
                        {
                            nodePackage = await nodePostgreSQLConverter.NodePackageAsync(packageId, grouping.Key, cancellationToken: cancellationToken);
                            nodePackages[packageId] = nodePackage;
                        }

                        // The jobs of a script that is disabled or gone are the sweep's to cancel, and then the workflow ends.
                        canStart |= nodePackage is null || nodePackage.DisabledAt is not null
                            || nodeUserMachineResults.CanStartNodePackage(nodePackage.Manifest, nodeWaitingWorkflowResult.Target, nodeWaitingWorkflowResult.NodeId, nodeWaitingWorkflowResult.AllowedNodeIds, nodeStatusOptions, nodeHeartbeatSignal, dateTimeOffset);
                    }

                    if (!canStart)
                    {
                        ids.Add(nodeWaitingWorkflowResult.WorkflowId);
                    }
                }
            }

            return await nodePostgreSQLConverter.SetNodeStuckWorkflowsAsync(ids, cancellationToken: cancellationToken);
        }
    }
}
