using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Brings one workflow as far as it can go now (18 §5.3): it takes the collections apart that its steps run over, lets the database make the jobs, and wakes the machines that may take or must stop them.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats.</param>
        /// <param name="nodeServerStepQueue">Where the steps wait that the server itself runs.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The status of the workflow after it; Undefined when nothing could be done, for example while the service is off.</returns>
        public static async Task<NodeWorkflowStatus> RunNodeWorkflowAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeHeartbeatSignal nodeHeartbeatSignal, NodeServerStepQueue nodeServerStepQueue, TimeProvider timeProvider, Guid workflowId, CancellationToken cancellationToken = default)
        {
            NodeConfiguration nodeConfiguration = nodeServiceState.NodeConfiguration;

            // Without its folder no artifact would be found, which is not a reason to fail the workflow.
            if (!nodeConfiguration.Enabled || Query.ArtifactsDirectory(nodeServiceState.Directory, nodeConfiguration.ArtifactsDirectory) is not string directory
                || await nodePostgreSQLConverter.NodeWorkflowOwnerUserIdAsync(workflowId, cancellationToken: cancellationToken) is not int userId)
            {
                return NodeWorkflowStatus.Undefined;
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(userId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeUserMachineResults is null)
            {
                return NodeWorkflowStatus.Undefined;
            }

            string directory_Split = Path.Combine(Query.ArtifactUploadDirectory(directory), Constants.DirectoryName.SplitPrefix + Guid.NewGuid().ToString("N"));
            NodeWorkflowFiles nodeWorkflowFiles = new(
                sha256 => File.Exists(Query.ArtifactPath(directory, sha256)),
                (nodeWorkflowElement, hasRow) =>
                {
                    string path = Query.ArtifactPath(directory, nodeWorkflowElement.Sha256)!;
                    if (hasRow && File.Exists(path))
                    {
                        return false;
                    }

                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    File.Move(nodeWorkflowElement.Path, path, true);
                    return true;
                });

            try
            {
                while (true)
                {
                    DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                    NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);

                    NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await nodePostgreSQLConverter.AdvanceNodeWorkflowAsync(
                        workflowId,
                        nodeWorkflowFiles,
                        (packageManifest, nodeJobTarget) => nodeUserMachineResults.PreferredNodeIds(packageManifest, nodeJobTarget, nodeStatusOptions, nodeHeartbeatSignal, dateTimeOffset),
                        nodeConfiguration.MinimumWindowsBuild,
                        nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest),
                        cancellationToken: cancellationToken);

                    foreach (Guid nodeId in nodeWorkflowAdvanceResult.NodeIds ?? [])
                    {
                        nodeHeartbeatSignal.Wake(nodeId);
                    }

                    foreach ((string stepId, string packageKey) in nodeWorkflowAdvanceResult.ServerSteps)
                    {
                        // With too many of the account waiting it stays in the database, and the timer brings it again.
                        nodeServerStepQueue.Enqueue(new NodeServerStepItem(userId, workflowId, stepId, packageKey), nodeSettingResults.First(x => x.Key == "steps.maxWaiting").Value);
                    }

                    if (nodeWorkflowAdvanceResult.JobCount > 0)
                    {
                        List<Guid> nodeIds = [.. nodeUserMachineResults.Select(x => x.Node.Id)];
                        foreach (Guid nodeId in nodeIds)
                        {
                            nodeHeartbeatSignal.Wake(nodeId);
                        }

                        if (nodeWorkflowAdvanceResult.HasHeadStart)
                        {
                            // The machines the head start keeps out ask again when it ends. Not awaited: other workflows wait behind this one.
                            _ = nodeHeartbeatSignal.WakeAfterAsync(nodeIds, DiGi.Node.Constants.Duration.HeadStart, timeProvider, CancellationToken.None);
                        }
                    }

                    if (nodeWorkflowAdvanceResult.CollectionSha256 is not string sha256 || nodeWorkflowFiles.Elements.ContainsKey(sha256))
                    {
                        return nodeWorkflowAdvanceResult.Status;
                    }

                    nodeWorkflowFiles.Elements[sha256] = await SplitNodeArtifactAsync(Query.ArtifactPath(directory, sha256), directory_Split, cancellationToken);
                }
            }
            finally
            {
                try
                {
                    if (Directory.Exists(directory_Split))
                    {
                        Directory.Delete(directory_Split, true);
                    }
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // The timer deletes it a day later.
                    Serilog.Modify.Log(exception, "{Method}: {Path} could not be deleted", nameof(RunNodeWorkflowAsync), directory_Split);
                }
            }
        }
    }
}
