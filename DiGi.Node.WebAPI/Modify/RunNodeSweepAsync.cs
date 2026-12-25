using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Runs one pass of the timer (17 §7.2): old script versions, the sweeps of 05 §4 for everybody, lapsed keys and the events only time causes, the pending mail, the running workflows, once a day the account reconciliation, unused machines and retention, and the unfinished uploads.
        /// <para>Only one pass runs at a time, also across hosts. While the node features are off only the daily work and the clean-up of uploads run. In the startup grace no lease and no window ends and no machine is told about. While everything is stopped nobody is told that a job cannot start or waits, or that a workflow is stuck.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeSweepState">Where the times of the passes are kept.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="nodeMailSender">The seam to the mail queue.</param>
        /// <param name="userDirectory">The accounts of the platform, or null; without it no account is reconciled.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="nodeServerStepQueue">Where the steps wait that the server itself runs.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on, or null to leave the state of the storage as it is.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the pass finished; false when another pass runs or the database is not available.</returns>
        public static async Task<bool> RunNodeSweepAsync(
            this NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeServiceState nodeServiceState,
            NodeSweepState nodeSweepState,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            INodeMailSender nodeMailSender,
            IUserDirectory? userDirectory,
            TimeProvider timeProvider,
            NodeServerStepQueue nodeServerStepQueue,
            NodeArtifactDisk? nodeArtifactDisk = null,
            CancellationToken cancellationToken = default)
        {
            // Read first: switching the service on again restarts the grace.
            NodeConfiguration nodeConfiguration = nodeServiceState.NodeConfiguration;

            await using NodeSweepLock? nodeSweepLock = await nodePostgreSQLConverter.NodeSweepLockAsync(cancellationToken: cancellationToken);
            if (nodeSweepLock is null)
            {
                return false;
            }

            if (nodeConfiguration.Enabled)
            {
                // Before the sweep, which cancels the waiting jobs of a disabled script.
                // Without a value in Node.json it is the solver this server was built with, so a new server disables the old scripts by itself (D102).
                await nodePostgreSQLConverter.DisableOutdatedNodePackagesAsync(nodeConfiguration.SolverVersion ?? GIS.Analytical.Solar.Constants.Default.SolarSolverVersion, cancellationToken: cancellationToken);

                for (int i = 0; i < 100; i++)
                {
                    NodeSweepResult? nodeSweepResult = await nodePostgreSQLConverter.SweepNodeJobsAsync(null, nodeServiceState.NodeStartupGrace, cancellationToken: cancellationToken);
                    if (nodeSweepResult is null || !nodeSweepResult.HasMore)
                    {
                        break;
                    }
                }

                // Requests of AI models that nobody answered end, those of a token that is gone with them, and a new token is told once (19 §5).
                // Before the mail pass, so a new token is mailed in the same pass. Tokens that cannot be read say nothing about any token.
                List<NodeAccessToken>? nodeAccessTokens = userDirectory is null ? null : await userDirectory.NodeAccessTokensAsync(cancellationToken: cancellationToken);
                await nodePostgreSQLConverter.SweepNodeAiAsync(null, nodeAccessTokens, 1000, cancellationToken: cancellationToken);

                await nodePostgreSQLConverter.LapseNodePendingKeysAsync(cancellationToken: cancellationToken);

                if (!nodeServiceState.NodeStartupGrace.IsActive)
                {
                    await nodePostgreSQLConverter.InsertNodeMachineTimelyEventsAsync(cancellationToken: cancellationToken);
                }

                if (await nodePostgreSQLConverter.IsNodeServiceStoppedAsync(cancellationToken: cancellationToken) == false)
                {
                    await nodePostgreSQLConverter.InsertNodeLongWaitingJobEventsAsync(cancellationToken: cancellationToken);
                    await nodePostgreSQLConverter.InsertNodeCannotStartEventsAsync(nodeServiceState, nodeHeartbeatSignal, timeProvider, cancellationToken);
                }

                List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
                if (nodeArtifactDisk is not null)
                {
                    await nodePostgreSQLConverter.MeasureNodeStorageAsync(nodeServiceState, nodeArtifactDisk, nodeSettingResults, cancellationToken);
                }

                // Whatever a signal did not bring forward: a job that expired, a stop that ended, a restart of the service.
                foreach (Guid workflowId in await nodePostgreSQLConverter.ActiveNodeWorkflowIdsAsync(cancellationToken: cancellationToken) ?? [])
                {
                    try
                    {
                        await nodePostgreSQLConverter.RunNodeWorkflowAsync(nodeServiceState, nodeHeartbeatSignal, nodeServerStepQueue, timeProvider, workflowId, cancellationToken);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception exception)
                    {
                        // One workflow that cannot go on must not hold up the others.
                        Serilog.Modify.Log(exception, "{Method}: workflow {WorkflowId} could not be advanced", nameof(RunNodeSweepAsync), workflowId);
                    }
                }

                // After the workflows went on, so one that has just made new jobs is seen with them.
                if (await nodePostgreSQLConverter.IsNodeServiceStoppedAsync(cancellationToken: cancellationToken) == false)
                {
                    await nodePostgreSQLConverter.InsertNodeWorkflowStuckEventsAsync(nodeServiceState, nodeHeartbeatSignal, timeProvider, cancellationToken);
                }

                await nodePostgreSQLConverter.ReleaseNodeWorkflowArtifactsAsync(nodeSettingResults, cancellationToken: cancellationToken);

                List<(NodeUser NodeUser, List<NodeEvent> NodeEvents)>? pending = await nodePostgreSQLConverter.NodePendingMailEventsAsync(cancellationToken: cancellationToken);
                foreach ((NodeUser nodeUser, List<NodeEvent> nodeEvents) in pending ?? [])
                {
                    List<Guid>? ids = await nodeMailSender.SendAsync(nodeUser, nodeEvents, cancellationToken);
                    if (ids is { Count: > 0 })
                    {
                        await nodePostgreSQLConverter.SetNodeEventsEmailedAsync(ids, cancellationToken: cancellationToken);
                    }
                }
            }

            string? directory_Artifacts = Query.ArtifactsDirectory(nodeServiceState.Directory, nodeConfiguration.ArtifactsDirectory);
            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            bool isDaily = nodeSweepState.LastDailyAt is not DateTimeOffset lastDailyAt || dateTimeOffset - lastDailyAt >= DiGi.Node.Constants.Duration.DailySweep;
            if (isDaily)
            {
                await nodePostgreSQLConverter.ReconcileNodeAccountsAsync(userDirectory, cancellationToken: cancellationToken);
                await nodePostgreSQLConverter.RevokeUnusedNodeKeysAsync(cancellationToken: cancellationToken);
                await nodePostgreSQLConverter.DeleteExpiredNodeDataAsync(cancellationToken: cancellationToken);
            }

            // After the reconciliation, so the files of an account it deleted go in the same pass.
            await nodePostgreSQLConverter.SweepNodeArtifactUploadsAsync(directory_Artifacts, cancellationToken);
            await nodePostgreSQLConverter.SweepNodeArtifactsAsync(directory_Artifacts, isDaily, cancellationToken);
            if (isDaily)
            {
                nodeSweepState.LastDailyAt = dateTimeOffset;
            }

            // The first pass also ends an alarm left open before a restart.
            bool isStalled = nodeSweepState.LastCompletedAt is null || nodeSweepState.IsNodeSweepStalled(dateTimeOffset);
            nodeSweepState.LastCompletedAt = dateTimeOffset;
            if (isStalled)
            {
                nodeServiceState.CloseAlarm(DiGi.Node.Constants.AlarmKey.SweepStalled);
            }

            return true;
        }
    }
}
