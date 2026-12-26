using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Runs the server steps in the background, one at a time on the whole server (18 §7, D88): on a share of the processors, with a time limit, and not while the disk is nearly full.
    /// </summary>
    public class NodeServerStepService : BackgroundService
    {
        // Well below the 5 s in which "Stop now" must stop a running step (04 §5.1).
        private static readonly TimeSpan checkInterval = TimeSpan.FromSeconds(2);

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeServiceState nodeServiceState;
        private readonly NodeServerStepQueue nodeServerStepQueue;
        private readonly NodeWorkflowSignal nodeWorkflowSignal;
        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;
        private readonly Dictionary<string, int> failureCounts = new(StringComparer.Ordinal);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepService"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeServerStepQueue">The steps that wait.</param>
        /// <param name="nodeWorkflowSignal">Where a workflow is brought forward after its step.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, woken when a failed step cancelled jobs.</param>
        public NodeServerStepService(NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeServerStepQueue nodeServerStepQueue, NodeWorkflowSignal nodeWorkflowSignal, NodeHeartbeatSignal nodeHeartbeatSignal)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServiceState = nodeServiceState;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.nodeWorkflowSignal = nodeWorkflowSignal;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
        }

        /// <summary>
        /// Runs one step after the other until the host stops.
        /// </summary>
        /// <param name="stoppingToken">The token of the host.</param>
        /// <returns>A task that ends when the host stops.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();

            await foreach (NodeServerStepItem nodeServerStepItem in nodeServerStepQueue.ReadAllAsync(stoppingToken))
            {
                IActionResult? actionResult = null;
                try
                {
                    while (nodeServiceState.StorageState == NodeStorageState.Full)
                    {
                        await Task.Delay(checkInterval, stoppingToken);
                    }

                    if (nodeServerStepItem.Func is Func<CancellationToken, Task<IActionResult>> func)
                    {
                        actionResult = await WorkAsync(nodeServerStepItem, func, stoppingToken);
                    }
                    else
                    {
                        await StepAsync(nodeServerStepItem.WorkflowId!.Value, nodeServerStepItem.StepId!, nodeServerStepItem.PackageKey, stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    // A step of a workflow comes back with the timer.
                    Serilog.Modify.Log(exception, "{Type}: the server step {Name} could not be run", nameof(NodeServerStepService), nodeServerStepItem.PackageKey);
                }
                finally
                {
                    if (nodeServerStepItem.Func is not null)
                    {
                        string nodeErrorCode = nodeServerStepItem.PackageKey == DiGi.Node.Constants.ServerStep.Upload ? DiGi.Node.Constants.NodeErrorCode.ArtifactsUnavailable : DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable;
                        actionResult ??= Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, nodeErrorCode, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                    }

                    nodeServerStepQueue.End(nodeServerStepItem);
                    nodeServerStepItem.Completion.TrySetResult(actionResult);
                }

                // Only after the step left the queue, or the next one could not be put there.
                if (nodeServerStepItem.WorkflowId is Guid workflowId)
                {
                    nodeWorkflowSignal.Signal(workflowId);
                }
            }
        }

        private async Task<IActionResult?> WorkAsync(NodeServerStepItem nodeServerStepItem, Func<CancellationToken, Task<IActionResult>> func, CancellationToken stoppingToken)
        {
            (IActionResult? result, NodeJobReason nodeJobReason, _) = await RunAsync(func, nodeServerStepItem.Timeout, null, stoppingToken);
            Count(nodeServerStepItem.PackageKey, nodeJobReason is NodeJobReason.Timeout or NodeJobReason.Crash);
            return result;
        }

        private async Task StepAsync(Guid workflowId, string stepId, string packageKey, CancellationToken stoppingToken)
        {
            if (!nodeServiceState.NodeConfiguration.Enabled
                || nodeServerStepQueue.NodeServerSteps.FirstOrDefault(x => $"{x.PackageManifest.Name}@{x.PackageManifest.Version}" == packageKey) is not INodeServerStep nodeServerStep
                || await nodePostgreSQLConverter.StartNodeServerStepAsync(workflowId, stepId, cancellationToken: stoppingToken) is not NodeServerStepStartResult nodeServerStepStartResult)
            {
                return;
            }

            NodeServerStepResult? nodeServerStepResult = null;
            NodeJobReason nodeJobReason = nodeServerStepStartResult.Reason;
            bool isStopped = false;
            if (nodeJobReason == NodeJobReason.Undefined)
            {
                NodeServerStepContext nodeServerStepContext = new(nodeServerStepStartResult.UserId, workflowId, nodeServerStepStartResult.ParametersJson, nodeServerStepStartResult.Inputs, nodeServerStepStartResult.IsTrial, stepId);
                (nodeServerStepResult, nodeJobReason, isStopped) = await RunAsync(x => nodeServerStep.ExecuteAsync(nodeServerStepContext, x), nodeServerStep.Timeout, workflowId, stoppingToken);
                if (!isStopped)
                {
                    Count(packageKey, nodeJobReason != NodeJobReason.Undefined || nodeServerStepResult is null);
                }

                if (!isStopped && nodeJobReason == NodeJobReason.Undefined)
                {
                    nodeJobReason = nodeServerStepResult?.Outputs is not null ? NodeJobReason.Undefined : nodeServerStepResult is null || nodeServerStepResult.Reason == NodeJobReason.Undefined ? NodeJobReason.OutputMismatch : nodeServerStepResult.Reason;
                }
            }

            // Also while the host stops, so the step does not look as if it were running.
            NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await nodePostgreSQLConverter.CompleteNodeServerStepAsync(workflowId, stepId, nodeJobReason, isStopped ? null : nodeServerStepResult?.Outputs, nodeServerStepResult?.Report, cancellationToken: CancellationToken.None);
            foreach (Guid nodeId in nodeWorkflowAdvanceResult.NodeIds)
            {
                nodeHeartbeatSignal.Wake(nodeId);
            }
        }

        // Runs the work on its own threads. The next step waits until this one has really ended, also when it is slow to stop.
        private async Task<(T? Result, NodeJobReason Reason, bool IsStopped)> RunAsync<T>(Func<CancellationToken, Task<T>> func, TimeSpan timeout, Guid? workflowId, CancellationToken stoppingToken)
            where T : class
        {
            // Settings that cannot be read give the smallest share, never the largest (24 §7).
            long percent = (await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: stoppingToken))?.Find(x => x.Key == "steps.cpuPercent")?.Value ?? 5;

            using NodeServerStepScheduler nodeServerStepScheduler = new((int)(Environment.ProcessorCount * percent / 100));
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            using CancellationTokenSource cancellationTokenSource_Timeout = new(timeout);
            using CancellationTokenRegistration cancellationTokenRegistration = cancellationTokenSource_Timeout.Token.Register(cancellationTokenSource.Cancel);

            Task<T> task = Task.Factory.StartNew(() => func(cancellationTokenSource.Token), CancellationToken.None, TaskCreationOptions.DenyChildAttach, nodeServerStepScheduler).Unwrap();
            bool isStopped = false;
            while (await Task.WhenAny(task, Task.Delay(checkInterval, CancellationToken.None)) != task)
            {
                if (workflowId is not null && !isStopped && !await CanGoOnAsync(workflowId.Value, stoppingToken))
                {
                    isStopped = true;
                    await cancellationTokenSource.CancelAsync();
                }
            }

            try
            {
                return (await task, NodeJobReason.Undefined, false);
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
                return isStopped || stoppingToken.IsCancellationRequested ? (null, NodeJobReason.Undefined, true) : (null, NodeJobReason.Timeout, false);
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: a server step failed", nameof(NodeServerStepService));
                return (null, NodeJobReason.Crash, false);
            }
        }

        private async Task<bool> CanGoOnAsync(Guid workflowId, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested || !nodeServiceState.NodeConfiguration.Enabled)
            {
                return false;
            }

            try
            {
                return await nodePostgreSQLConverter.IsNodeWorkflowActiveAsync(workflowId, cancellationToken: cancellationToken) != false;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return false;
            }
            catch (Exception exception)
            {
                // A database that does not answer now is no reason to throw the work away.
                Serilog.Modify.Log(exception, "{Type}: workflow {WorkflowId} could not be read", nameof(NodeServerStepService), workflowId);
                return true;
            }
        }

        // The operator is told when the same step fails three times in a row (17 §3.6).
        private void Count(string packageKey, bool isFailed)
        {
            string key = $"{DiGi.Node.Constants.AlarmKey.ServerStepFailed}.{packageKey}";
            int failureCount = isFailed ? failureCounts.GetValueOrDefault(packageKey) + 1 : 0;
            if (failureCount == 3)
            {
                nodeServiceState.RaiseAlarm(key, NodeEventSeverity.Warning, new JsonObject() { ["alarm"] = $"the server step {packageKey} failed three times in a row" });
            }
            else if (!isFailed && (!failureCounts.TryGetValue(packageKey, out int failureCount_Before) || failureCount_Before >= 3))
            {
                // The first success after a start also ends an alarm left open before it.
                nodeServiceState.CloseAlarm(key);
            }

            failureCounts[packageKey] = failureCount;
        }
    }
}
