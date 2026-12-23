using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Does everything a running workflow is ready for (18 §5.3–5.5): it ends finished steps, applies their failure limits and the deadline, makes the jobs of steps that became ready, and ends the workflow.
        /// <para>It reads what is stored and repeats nothing, so it may be called at any time and as often as wanted: after a job ended, and by the timer for whatever was missed. When the answer names a collection, take it apart, add its elements to <paramref name="nodeWorkflowFiles"/> and call again.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="nodeWorkflowFiles">The files of the artifacts.</param>
        /// <param name="func_PreferredNodeIds">Ranks the machines of the account for the head start of a single job, or null for none.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs, or null for no minimum.</param>
        /// <param name="packageManifests_ServerStep">The steps this server itself can run (18 §7), or null for none. The answer names those that are ready.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What changed. The status is Undefined when nothing could be done, for example while the service is stopped.</returns>
        public static async Task<NodeWorkflowAdvanceResult> AdvanceNodeWorkflowAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid workflowId,
            NodeWorkflowFiles? nodeWorkflowFiles,
            Func<PackageManifest?, NodeJobTarget, List<Guid>>? func_PreferredNodeIds = null,
            int? minimumWindowsBuild = null,
            IEnumerable<PackageManifest>? packageManifests_ServerStep = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeWorkflowFiles is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // The lock of the account comes before the row, as everywhere; the owner of a workflow never changes.
            if (await npgsqlConnection.NodeWorkflowOwnerUserIdAsync(workflowId, commandTimeout, cancellationToken) is not int userId)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, NodeJobReason nodeJobReason_Stored, TimeSpan age) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
            if (nodeWorkflowRun is null || nodeWorkflowStatus != NodeWorkflowStatus.Running)
            {
                return new NodeWorkflowAdvanceResult(nodeWorkflowStatus, nodeJobReason_Stored);
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            // The stop cancels the workflow itself; this one it did not reach. It ends while everything is stopped, too.
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.Job} WHERE workflow_id = @id AND status = 12 AND reason = {(int)NodeJobReason.StoppedByOperator});", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true)
                {
                    return await EndAsync(NodeWorkflowStatus.Canceled, NodeJobReason.StoppedByOperator);
                }
            }

            if (await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            if (age > TimeSpan.FromDays(nodeSettingResults.First(x => x.Key == "workflows.deadlineDays").Value))
            {
                return await EndAsync(NodeWorkflowStatus.Failed, NodeJobReason.DeadlineExceeded);
            }

            List<NodeWorkflowStep> nodeWorkflowSteps = nodeWorkflowRun.NodeWorkflow.Steps ?? [];
            Dictionary<string, NodeWorkflowStepState> nodeWorkflowStepStates = await npgsqlConnection.NodeWorkflowStepStatesAsync(workflowId, commandTimeout, cancellationToken) ?? [];
            List<NodePackage> nodePackages = await npgsqlConnection.NodeSystemPackagesAsync(nodeWorkflowStepStates.Values.Select(x => x.PackageSha256).OfType<string>(), commandTimeout, cancellationToken) ?? [];
            Dictionary<string, NodePackage> dictionary_Package = new(StringComparer.Ordinal);
            HashSet<string> stepIds_Server = new(StringComparer.Ordinal);
            foreach (NodeWorkflowStepState nodeWorkflowStepState in nodeWorkflowStepStates.Values)
            {
                if (packageManifests_ServerStep?.FirstOrDefault(x => $"{x.Name}@{x.Version}" == nodeWorkflowStepState.PackageSha256) is PackageManifest packageManifest_ServerStep)
                {
                    stepIds_Server.Add(nodeWorkflowStepState.StepId);
                    dictionary_Package[nodeWorkflowStepState.StepId] = new NodePackage(Guid.Empty, nodeWorkflowStepState.PackageSha256, packageManifest_ServerStep, null, null);
                }
                else if (nodePackages.Find(x => x.Sha256 == nodeWorkflowStepState.PackageSha256) is NodePackage nodePackage && nodePackage.Manifest is not null)
                {
                    dictionary_Package[nodeWorkflowStepState.StepId] = nodePackage;
                }
            }

            if (nodeWorkflowSteps.Count == 0 || !nodeWorkflowSteps.TrueForAll(x => x.Id is not null && nodeWorkflowStepStates.ContainsKey(x.Id) && dictionary_Package.ContainsKey(x.Id)))
            {
                return await EndAsync(NodeWorkflowStatus.Failed, NodeJobReason.PackageDisabled);
            }

            Dictionary<string, PackageManifest> packageManifests = dictionary_Package.ToDictionary(x => x.Key, x => x.Value.Manifest!, StringComparer.Ordinal);
            Dictionary<string, NodeArtifactItem>? nodeArtifactItems = await npgsqlConnection.NodeArtifactItemsAsync(userId, nodeWorkflowRun.NodeWorkflow.NodeWorkflowInputArtifactIds(nodeWorkflowRun.ParametersJson), commandTimeout, cancellationToken);
            await ReserveAsync();

            int jobCount = 0;
            bool hasHeadStart = false;
            Dictionary<string, string> serverSteps = new(StringComparer.Ordinal);
            string? collectionSha256 = null;
            bool isChanged = true;
            while (isChanged)
            {
                isChanged = false;

                foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflowSteps)
                {
                    NodeWorkflowStepState nodeWorkflowStepState = nodeWorkflowStepStates[nodeWorkflowStep.Id!];
                    NodeJobReason nodeJobReason = NodeJobReason.Undefined;
                    long? refusedJobCount = null;
                    bool isReady = nodeWorkflowStep.NodeWorkflowProducerIds().TrueForAll(x => nodeWorkflowStepStates.TryGetValue(x, out NodeWorkflowStepState? nodeWorkflowStepState_Producer) && nodeWorkflowStepState_Producer.Status == NodeWorkflowStepStatus.Succeeded);

                    if (stepIds_Server.Contains(nodeWorkflowStep.Id!))
                    {
                        // Also one that is running: after a restart of the server it has to start again, and its queue knows the one that is there.
                        if (isReady && (int)nodeWorkflowStepState.Status < 10)
                        {
                            serverSteps[nodeWorkflowStep.Id!] = nodeWorkflowStepState.PackageSha256!;
                        }
                    }
                    else if (nodeWorkflowStepState.Status == NodeWorkflowStepStatus.Running)
                    {
                        int maxFailedCount = nodeWorkflowRun.NodeWorkflow.FailurePolicies?.Find(x => x.StepId == nodeWorkflowStep.Id).MaxFailedCount(nodeWorkflowStepState.TotalCount ?? 0) ?? 0;
                        if (nodeWorkflowStepState.FailedCount > maxFailedCount)
                        {
                            nodeJobReason = NodeJobReason.StepFailed;
                        }
                        else if (nodeWorkflowStepState.ActiveJobCount == 0)
                        {
                            await StepAsync(nodeWorkflowStepState, NodeWorkflowStepStatus.Succeeded);
                            isChanged = true;
                        }
                    }
                    else if (nodeWorkflowStepState.Status == NodeWorkflowStepStatus.Waiting && isReady)
                    {
                        NodeWorkflowExpandResult nodeWorkflowExpandResult = await npgsqlConnection.ExpandNodeWorkflowStepAsync(
                            nodeWorkflowRun,
                            nodeWorkflowStep,
                            dictionary_Package[nodeWorkflowStep.Id!],
                            nodeWorkflowFiles,
                            nodeSettingResults,
                            func_PreferredNodeIds,
                            minimumWindowsBuild,
                            commandTimeout,
                            cancellationToken);

                        nodeJobReason = nodeWorkflowExpandResult.Reason;
                        refusedJobCount = nodeWorkflowExpandResult.RefusedJobCount;
                        jobCount += nodeWorkflowExpandResult.JobCount;
                        hasHeadStart |= nodeWorkflowExpandResult.HasHeadStart;
                        collectionSha256 ??= nodeWorkflowExpandResult.CollectionSha256;
                        isChanged |= nodeJobReason == NodeJobReason.Undefined && nodeWorkflowExpandResult.CollectionSha256 is null;
                    }

                    if (nodeJobReason != NodeJobReason.Undefined)
                    {
                        await StepAsync(nodeWorkflowStepState, NodeWorkflowStepStatus.Failed);
                        return await EndAsync(NodeWorkflowStatus.Failed, nodeJobReason, refusedJobCount);
                    }
                }

                if (isChanged)
                {
                    nodeWorkflowStepStates = await npgsqlConnection.NodeWorkflowStepStatesAsync(workflowId, commandTimeout, cancellationToken) ?? [];

                    // Each step makes the storage it needs known to the next one.
                    await ReserveAsync();
                }
            }

            if (nodeWorkflowStepStates.Values.All(x => x.Status == NodeWorkflowStepStatus.Succeeded))
            {
                return await EndAsync(NodeWorkflowStatus.Succeeded, NodeJobReason.Undefined);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Running, NodeJobReason.Undefined, jobCount, null, collectionSha256, hasHeadStart, serverSteps);

            async Task<NodeWorkflowAdvanceResult> EndAsync(NodeWorkflowStatus nodeWorkflowStatus_End, NodeJobReason nodeJobReason_End, long? refusedJobCount_End = null)
            {
                NodeWorkflowAdvanceResult result = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, nodeWorkflowStatus_End, nodeJobReason_End, nodeSettingResults, refusedJobCount_End, commandTimeout, cancellationToken);
                await npgsqlTransaction.CommitAsync(cancellationToken);

                return result;
            }

            async Task StepAsync(NodeWorkflowStepState nodeWorkflowStepState, NodeWorkflowStepStatus nodeWorkflowStepStatus)
            {
                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.WorkflowStep} SET status = @status, failed_count = @failed_count WHERE workflow_id = @workflow_id AND step_id = @step_id;", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_id", NpgsqlDbType.Text) { Value = nodeWorkflowStepState.StepId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)nodeWorkflowStepStatus });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("failed_count", NpgsqlDbType.Integer) { Value = nodeWorkflowStepState.FailedCount });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            async Task ReserveAsync()
            {
                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Workflow} SET reserved_bytes = @reserved_bytes WHERE id = @id;", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reserved_bytes", NpgsqlDbType.Bigint) { Value = nodeWorkflowRun.NodeWorkflow.NodeWorkflowReservedBytes(packageManifests, nodeWorkflowRun.ParametersJson, nodeArtifactItems, nodeWorkflowStepStates) });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
        }
    }
}
