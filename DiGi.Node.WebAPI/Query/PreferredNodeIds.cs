using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Ranks the machines that could start a job now, the best first; the first of them gets the head start (04 §3.4, D57).
        /// </summary>
        /// <param name="nodeUserMachineResults">The machines of the account.</param>
        /// <param name="packageManifest">The script of the job.</param>
        /// <param name="nodeJobTarget">Which machines may run the job.</param>
        /// <param name="nodeStatusOptions">The values the status of a machine is read with.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="dateTimeOffset">The time now.</param>
        /// <returns>The ids of the machines; empty when none is available or fits.</returns>
        public static List<Guid> PreferredNodeIds(this IEnumerable<NodeUserMachineResult>? nodeUserMachineResults, PackageManifest? packageManifest, NodeJobTarget nodeJobTarget, NodeStatusOptions nodeStatusOptions, NodeHeartbeatSignal nodeHeartbeatSignal, DateTimeOffset dateTimeOffset)
        {
            return [.. (nodeUserMachineResults ?? [])
                .Where(x => (nodeJobTarget != NodeJobTarget.OwnNodes || x.Role == NodeAccessRole.Owner) && x.IsNodePackageAllowed(packageManifest))
                .Select(x => (Machine: x, Status: DiGi.Node.Query.NodeStatus(x.Node, x.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(x.Node.Id), dateTimeOffset), x.NodeFitResult(packageManifest).NodeFit))
                .Where(x => x.Status == NodeStatus.Available && x.NodeFit is NodeFit.Fits or NodeFit.BelowRecommended)
                .OrderBy(x => DiGi.Node.Query.NodeRankKey(x.NodeFit, x.Status, x.Machine.IsDefault, x.Machine.Role == NodeAccessRole.Owner, x.Machine.QueuedJobs, x.Machine.Node.Specification?.Benchmark?.MultiThread))
                .Select(x => x.Machine.Node.Id)];
        }
    }
}
