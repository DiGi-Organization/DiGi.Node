using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Adds to saved setups what only the present tells: the version a run would take and what differs from the last time (25 §6).
        /// <para>Everything is read once for all the setups: the scripts, the workflow definitions, the machines, the input files and the right to write shared data.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodeRunSetupResults">The stored setups with their last runs.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeAdminConfiguration">The keys of the system definitions.</param>
        /// <param name="packageManifests_ServerStep">The steps the server itself runs.</param>
        /// <param name="userDirectory">The accounts of the platform.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The setups in the same order, or null when the data cannot be read.</returns>
        public static async Task<List<NodeRunSetupResult>?> NodeRunSetupStatesAsync(
            this NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeUser nodeUser,
            IReadOnlyList<NodeRunSetupResult> nodeRunSetupResults,
            NodeServiceState nodeServiceState,
            NodeAdminConfiguration nodeAdminConfiguration,
            IEnumerable<PackageManifest> packageManifests_ServerStep,
            IUserDirectory userDirectory,
            CancellationToken cancellationToken = default)
        {
            if (nodeRunSetupResults.Count == 0)
            {
                return [];
            }

            List<NodeRunSetup> nodeRunSetups = [.. nodeRunSetupResults.Select(x => x.NodeRunSetup!)];

            Dictionary<(string Name, PackageTrust Trust), NodePackage>? nodePackages_Newest = await nodePostgreSQLConverter.NodePackagesNewestAsync(nodeRunSetups.Where(x => x.PackageName is not null).Select(x => x.PackageName!), nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodePackages_Newest is null)
            {
                return null;
            }

            List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>? definitions = [];
            if (nodeRunSetups.Exists(x => x.WorkflowName is not null))
            {
                definitions = await nodePostgreSQLConverter.NodeWorkflowDefinitionsAsync(nodeServiceState, nodeAdminConfiguration, packageManifests_ServerStep, cancellationToken);
                if (definitions is null)
                {
                    return null;
                }
            }

            // The newest version of each workflow; the definitions can hold several of one name.
            Dictionary<string, (NodeWorkflow NodeWorkflow, List<PackageManifest> PackageManifests)> workflows = new(StringComparer.Ordinal);
            foreach ((NodeWorkflow nodeWorkflow, _, Dictionary<string, NodePackage> nodePackages) in definitions)
            {
                if (nodeWorkflow.Name is string name && (!workflows.TryGetValue(name, out (NodeWorkflow NodeWorkflow, List<PackageManifest> PackageManifests) item) || DiGi.Node.Query.IsVersionNewer(nodeWorkflow.Version, item.NodeWorkflow.Version)))
                {
                    workflows[name] = (nodeWorkflow, [.. nodePackages.Values.Select(x => x.Manifest!)]);
                }
            }

            List<NodeUserMachineResult>? nodeUserMachineResults = [];
            if (nodeRunSetups.Exists(x => x.NodeId is not null))
            {
                nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeUserMachineResults is null)
                {
                    return null;
                }
            }

            Dictionary<Guid, List<string>> artifactIds = [];
            foreach (NodeRunSetup nodeRunSetup in nodeRunSetups)
            {
                if (nodeRunSetup.WorkflowName is string name && workflows.TryGetValue(name, out (NodeWorkflow NodeWorkflow, List<PackageManifest> PackageManifests) item))
                {
                    artifactIds[nodeRunSetup.Id] = item.NodeWorkflow.NodeWorkflowInputArtifactIds(nodeRunSetup.ParametersJson);
                }
            }

            Dictionary<string, NodeArtifactItem>? nodeArtifactItems = await nodePostgreSQLConverter.NodeArtifactItemsAsync(nodeUser.UserId, artifactIds.Values.SelectMany(x => x), cancellationToken: cancellationToken);
            if (nodeArtifactItems is null)
            {
                return null;
            }

            bool? isSharedDataWriter = null;
            List<NodeRunSetupResult> result = [];
            foreach (NodeRunSetupResult nodeRunSetupResult in nodeRunSetupResults)
            {
                NodeRunSetup nodeRunSetup = nodeRunSetupResult.NodeRunSetup!;

                Guid? packageId = null;
                string? version = null;
                string? parametersSchemaJson = null;
                bool writesSharedData = false;
                List<PackageManifest> packageManifests = [];
                List<string> artifactIds_Missing = [];
                if (nodeRunSetup.PackageName is string packageName)
                {
                    if (nodePackages_Newest.TryGetValue((packageName, nodeRunSetup.Trust), out NodePackage? nodePackage) && nodePackage.Manifest is PackageManifest packageManifest)
                    {
                        packageId = nodePackage.Id;
                        version = packageManifest.Version;
                        parametersSchemaJson = packageManifest.ParametersJson;
                        packageManifests.Add(packageManifest);
                    }
                }
                else if (nodeRunSetup.WorkflowName is string workflowName && workflows.TryGetValue(workflowName, out (NodeWorkflow NodeWorkflow, List<PackageManifest> PackageManifests) item))
                {
                    version = item.NodeWorkflow.Version;
                    parametersSchemaJson = item.NodeWorkflow.ParametersJson;

                    // The steps of the server run on no machine; the storing one writes shared data for an account that may.
                    packageManifests = [.. item.PackageManifests.Where(x => !DiGi.Node.Query.IsServerStepName(x.Name))];
                    writesSharedData = item.PackageManifests.Exists(x => x.Name == DiGi.Node.Constants.ServerStep.GISStoreSolarRadiation);
                    artifactIds_Missing = [.. artifactIds[nodeRunSetup.Id].Where(x => !nodeArtifactItems.ContainsKey(x))];
                }

                if (writesSharedData && isSharedDataWriter is null)
                {
                    isSharedDataWriter = await userDirectory.IsSharedDataWriterAsync(nodeUser.UserId, cancellationToken: cancellationToken);
                }

                string? machineMessage = null;
                if (version is not null && nodeRunSetup.NodeId is Guid nodeId)
                {
                    machineMessage = NodeRunSetupMachineMessage(nodeUserMachineResults.Find(x => x.Node.Id == nodeId), packageManifests);
                }

                result.Add(new NodeRunSetupResult(
                    nodeRunSetup,
                    packageId,
                    version,
                    nodeRunSetup.NodeRunSetupDifferences(version, parametersSchemaJson, machineMessage, artifactIds_Missing, writesSharedData ? isSharedDataWriter : null),
                    nodeRunSetupResult.LastRunAt,
                    nodeRunSetupResult.LastRunFinishedAt,
                    nodeRunSetupResult.LastJobStatus,
                    nodeRunSetupResult.LastWorkflowStatus));
            }

            return result;

            // Why the chosen machine cannot run the steps any more, or null.
            static string? NodeRunSetupMachineMessage(NodeUserMachineResult? nodeUserMachineResult, IEnumerable<PackageManifest> packageManifests)
            {
                if (nodeUserMachineResult is null)
                {
                    return "The machine is no longer yours.";
                }

                foreach (PackageManifest packageManifest in packageManifests)
                {
                    NodeFitResult nodeFitResult = nodeUserMachineResult.NodeFitResult(packageManifest);
                    if (nodeFitResult.NodeFit == NodeFit.DoesNotFit)
                    {
                        return $"The script does not fit this machine: {string.Join(" ", nodeFitResult.NodeFitItems?.Select(x => x.Message) ?? [])}";
                    }

                    if (!nodeUserMachineResult.IsNodePackageAllowed(packageManifest))
                    {
                        return "You may not run this script on this machine.";
                    }
                }

                return null;
            }
        }

    }
}
