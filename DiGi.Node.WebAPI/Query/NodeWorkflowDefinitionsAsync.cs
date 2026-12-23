using DiGi.Node.Classes;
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
    public static partial class Query
    {
        /// <summary>
        /// Gets the workflows that can be started now: signed, without a mistake against the packages of their steps, and with none of these packages disabled (18 §5.6). The others are logged and left out.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeAdminConfiguration">The release keys the service trusts.</param>
        /// <param name="packageManifests_ServerStep">The steps the server itself runs (18 §7).</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The definitions, each with the SHA-256 of its signed text and the package of each step by the id of the step; null when the database does not answer.</returns>
        public static async Task<List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>?> NodeWorkflowDefinitionsAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeAdminConfiguration nodeAdminConfiguration, IEnumerable<PackageManifest> packageManifests_ServerStep, CancellationToken cancellationToken = default)
        {
            string? directory = nodeServiceState.NodeConfiguration.WorkflowsDirectory is not string workflowsDirectory || string.IsNullOrWhiteSpace(workflowsDirectory)
                ? null
                : Path.GetFullPath(workflowsDirectory, string.IsNullOrWhiteSpace(nodeServiceState.Directory) ? Directory.GetCurrentDirectory() : Path.GetFullPath(nodeServiceState.Directory));

            List<(NodeWorkflow NodeWorkflow, string Sha256)> definitions = Create.NodeWorkflowDefinitions(directory, nodeAdminConfiguration.ReleaseKeys);
            List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)> result = [];
            if (definitions.Count == 0)
            {
                return result;
            }

            List<NodePackage>? nodePackages = await nodePostgreSQLConverter.NodeSystemPackagesAsync(definitions.SelectMany(x => x.NodeWorkflow.Steps ?? []).Select(x => $"{x.PackageName}@{x.PackageVersion}").Distinct(StringComparer.Ordinal), cancellationToken: cancellationToken);
            if (nodePackages is null)
            {
                return null;
            }

            nodePackages.RemoveAll(x => x.DisabledAt is not null || x.Manifest is null || x.Sha256 is null || DiGi.Node.Query.IsServerStepName(x.Manifest.Name));
            nodePackages.AddRange(packageManifests_ServerStep.Select(x => new NodePackage(Guid.Empty, $"{x.Name}@{x.Version}", x, null, null)));
            foreach ((NodeWorkflow nodeWorkflow, string sha256) in definitions)
            {
                List<string> errors = nodeWorkflow.NodeWorkflowErrors(nodePackages.Select(x => x.Manifest!));
                if (errors.Count != 0)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the workflow {Name} {Version} is not offered. {Errors}", nameof(NodeWorkflowDefinitionsAsync), nodeWorkflow.Name ?? string.Empty, nodeWorkflow.Version ?? string.Empty, string.Join(" ", errors));
                    continue;
                }

                result.Add((nodeWorkflow, sha256, nodeWorkflow.Steps!.ToDictionary(x => x.Id!, x => nodePackages.First(y => y.Manifest!.Name == x.PackageName && y.Manifest.Version == x.PackageVersion), StringComparer.Ordinal)));
            }

            return result;
        }
    }
}
