using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Tells the creator of each queued single job that has waited longer than their <c>notify.cannotStartMinutes</c> and that no machine could start, at most once an hour per job (17 §3.3, §7.2).
        /// <para>A machine could start it when the job may use it, the script is allowed on it and fits it, and it is not offline, paused or below the minimum version or Windows build. A busy machine counts: its job waits for its turn.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a database or readable settings.</returns>
        public static async Task<int> InsertNodeCannotStartEventsAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeHeartbeatSignal nodeHeartbeatSignal, TimeProvider timeProvider, CancellationToken cancellationToken = default)
        {
            List<NodeWaitingJobResult>? nodeWaitingJobResults = await nodePostgreSQLConverter.NodeWaitingJobResultsAsync(cancellationToken: cancellationToken);
            if (nodeWaitingJobResults is null)
            {
                return -1;
            }

            if (nodeWaitingJobResults.Count == 0)
            {
                return 0;
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return -1;
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);

            List<Guid> ids = [];
            foreach (IGrouping<int, NodeWaitingJobResult> grouping in nodeWaitingJobResults.GroupBy(x => x.UserId))
            {
                List<NodeSettingResult>? nodeSettingResults_User = await nodePostgreSQLConverter.NodeSettingResultsAsync(grouping.Key, cancellationToken: cancellationToken);
                NodeSettingResult? nodeSettingResult = nodeSettingResults_User?.Find(x => x.Key == "notify.cannotStartMinutes");
                if (nodeSettingResult is null)
                {
                    continue;
                }

                List<NodeWaitingJobResult> nodeWaitingJobResults_Due = [.. grouping.Where(x => dateTimeOffset - x.WaitingSince >= TimeSpan.FromMinutes(nodeSettingResult.Value))];
                if (nodeWaitingJobResults_Due.Count == 0)
                {
                    continue;
                }

                List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(grouping.Key, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeUserMachineResults is null)
                {
                    continue;
                }

                // A script that is disabled or gone is the sweep's to cancel.
                Dictionary<Guid, NodePackage?> nodePackages = [];
                foreach (NodeWaitingJobResult nodeWaitingJobResult in nodeWaitingJobResults_Due)
                {
                    if (!nodePackages.TryGetValue(nodeWaitingJobResult.PackageId, out NodePackage? nodePackage))
                    {
                        nodePackage = await nodePostgreSQLConverter.NodePackageAsync(nodeWaitingJobResult.PackageId, grouping.Key, cancellationToken: cancellationToken);
                        nodePackages[nodeWaitingJobResult.PackageId] = nodePackage;
                    }

                    if (nodePackage is null || nodePackage.DisabledAt is not null)
                    {
                        continue;
                    }

                    PackageManifest? packageManifest = nodePackage.Manifest;

                    bool canStart = nodeUserMachineResults.Any(x =>
                        (nodeWaitingJobResult.Target != NodeJobTarget.Node || x.Node.Id == nodeWaitingJobResult.NodeId)
                        && (nodeWaitingJobResult.Target != NodeJobTarget.OwnNodes || x.Role == NodeAccessRole.Owner)
                        && (nodeWaitingJobResult.AllowedNodeIds is null || nodeWaitingJobResult.AllowedNodeIds.Contains(x.Node.Id))
                        && x.IsNodePackageAllowed(packageManifest)
                        && x.NodeFitResult(packageManifest).NodeFit != NodeFit.DoesNotFit
                        && DiGi.Node.Query.NodeStatus(x.Node, x.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(x.Node.Id), dateTimeOffset) is NodeStatus.Available or NodeStatus.Busy or NodeStatus.BusyConnectionDelayed or NodeStatus.CheckingConnection);

                    if (!canStart)
                    {
                        ids.Add(nodeWaitingJobResult.JobId);
                    }
                }
            }

            return await nodePostgreSQLConverter.InsertNodeJobEventAsync(ids, NodeEventType.JobCannotStart, NodeEventSeverity.Warning, NodeEventActor.System, cancellationToken: cancellationToken);
        }
    }
}
