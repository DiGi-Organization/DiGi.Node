using DiGi.EPW.Classes;
using DiGi.GIS.Analytical.Solar;
using DiGi.GIS.Classes;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using DiGi.Node.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The server step <c>server.gis.storesolarradiation</c> (18 §7): the only way a workflow writes solar results to the shared table.
    /// <para>Each result is checked against the tile the server itself made for its job, a random sample of each machine is solved again by the server, and only then are the results stored, and only for an account that may write shared data (D38, D99). A disagreement stores nothing and marks the machine as disputed.</para>
    /// </summary>
    public class NodeStoreSolarRadiationServerStep : INodeServerStep
    {
        private const string name = "results";

        private readonly BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter;
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeServiceState nodeServiceState;
        private readonly IUserDirectory? userDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStoreSolarRadiationServerStep"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The node database.</param>
        /// <param name="nodeServiceState">The state of the service.</param>
        /// <param name="buildingSolarRadiationPostgreSQLConverter">The stored solar results, or null on a server without GIS data.</param>
        /// <param name="userDirectory">The accounts, or null on a host without them; then nobody may write shared data.</param>
        public NodeStoreSolarRadiationServerStep(NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter, IUserDirectory? userDirectory)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServiceState = nodeServiceState;
            this.buildingSolarRadiationPostgreSQLConverter = buildingSolarRadiationPostgreSQLConverter;
            this.userDirectory = userDirectory;
        }

        /// <inheritdoc/>
        public PackageManifest PackageManifest { get; } = new(
            DiGi.Node.Constants.ServerStep.GISStoreSolarRadiation,
            "1.0.0",
            PackageTrust.System,
            PackageKind.Step,
            1,
            null,
            null,
            null,
            null,
            NodeSandboxMode.Undefined,
            null,
            null,
            null,
            null,
            null,
            null,
            packagePorts_Input: [new PackagePort(name, NodeArtifactKind.Object, PackagePortCount.Many, [typeof(BuildingSolarRadiationTileResult).FullName!], null)],
            packagePorts_Output: [new PackagePort(name, NodeArtifactKind.Object, PackagePortCount.Many, [typeof(BuildingSolarRadiationTileResult).FullName!], null)]);

        /// <inheritdoc/>
        public TimeSpan Timeout => TimeSpan.FromHours(6);

        /// <inheritdoc/>
        public async Task<NodeServerStepResult> ExecuteAsync(NodeServerStepContext nodeServerStepContext, CancellationToken cancellationToken)
        {
            if (buildingSolarRadiationPostgreSQLConverter is null)
            {
                throw new InvalidOperationException("The server has no GIS data: the extension gis is not loaded or has no connection.");
            }

            string directory = Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory) ?? throw new InvalidOperationException("The folder of the artifacts is not known.");
            Guid workflowId = nodeServerStepContext.WorkflowId;
            List<string> sha256s = nodeServerStepContext.Inputs.TryGetValue(name, out List<string>? values) ? [.. values.Distinct(StringComparer.Ordinal)] : [];
            NodeServerStepResult result_Outputs = new(new Dictionary<string, List<string>>() { [name] = sha256s });
            if (sha256s.Count == 0)
            {
                return result_Outputs;
            }

            // A trial never writes shared data, whatever the account may: single tiles without a good check are of no use there (25 §3.3).
            if (nodeServerStepContext.IsTrial)
            {
                return new NodeServerStepResult(result_Outputs.Outputs!, new NodeServerStepReport(0, 0, "Trial"));
            }

            const int solverVersion = GIS.Analytical.Solar.Constants.Default.SolarSolverVersion;
            List<NodeServerStepSourceResult> nodeServerStepSourceResults = await nodePostgreSQLConverter.NodeServerStepSourceResultsAsync(workflowId, sha256s, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The jobs of the results could not be read.");
            HashSet<string> sha256s_Tile = await nodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(workflowId, DiGi.Node.Constants.ServerStep.GISBuildingTiles, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The tiles could not be read.");
            HashSet<string> sha256s_EPWFile = await nodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(workflowId, DiGi.Node.Constants.ServerStep.GISEPW, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The weather files could not be read.");

            NodeSolarTolerances? nodeSolarTolerances = Query.NodeSolarTolerances(solverVersion);
            bool isOtherSolverVersion = nodeSolarTolerances is null || nodeServerStepSourceResults.Any(x => x.SolverVersion is int value && value != solverVersion);

            // The first pass keeps only where each valid result is: a batch does not fit in memory.
            List<NodeSolarBatchItem> nodeSolarBatchItems = [];
            HashSet<(int CountyId, string Reference, double Radius)> keys = [];
            long count_Refused = 0;
            for (int i = 0; i < sha256s.Count && !isOtherSolverVersion; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string sha256 = sha256s[i];
                BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult = await Query.NodeArtifactObjectAsync<BuildingSolarRadiationTileResult>(directory, sha256, cancellationToken);
                List<BuildingSolarRadiationResult> buildingSolarRadiationResults = buildingSolarRadiationTileResult?.GetBuildingSolarRadiationResults(false) ?? [];
                if (buildingSolarRadiationResults.Any(x => x.SolverVersion != solverVersion))
                {
                    isOtherSolverVersion = true;
                    break;
                }

                // Only a tile and a weather file that the server itself made can be trusted: with others, a re-solve would agree with anything.
                NodeServerStepSourceResult? nodeServerStepSourceResult = nodeServerStepSourceResults.Find(x => x.Sha256 == sha256);
                List<string> sha256s_Tile_Job = nodeServerStepSourceResult?.Sha256s_Input.Where(sha256s_Tile.Contains).ToList() ?? [];
                List<string> sha256s_EPWFile_Job = nodeServerStepSourceResult?.Sha256s_Input.Where(sha256s_EPWFile.Contains).ToList() ?? [];
                BuildingSolarRadiationTile? buildingSolarRadiationTile = sha256s_Tile_Job.Count == 1 ? await Query.NodeArtifactObjectAsync<BuildingSolarRadiationTile>(directory, sha256s_Tile_Job[0], cancellationToken) : null;
                BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions = nodeServerStepSourceResult is null ? null : Create.NodeSolarSolveOptions(new NodeStepRequest(JsonNode.Parse(nodeServerStepSourceResult.InputJson) as JsonObject).ParametersJson);
                if (buildingSolarRadiationTileResult is null || nodeServerStepSourceResult is null || buildingSolarRadiationTile is null || sha256s_EPWFile_Job.Count != 1 || buildingSolarRadiationSolveOptions is null || buildingSolarRadiationTileResult.CountyId != buildingSolarRadiationTile.CountyId)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: artifact {Sha256} of workflow {WorkflowId} is refused: it is not the result of a job over a tile of the server", nameof(NodeStoreSolarRadiationServerStep), sha256, workflowId);
                    count_Refused += Math.Max(1, buildingSolarRadiationResults.Count);
                    continue;
                }

                NodeSolarBatchItem nodeSolarBatchItem = new(nodeServerStepSourceResult, sha256s_Tile_Job[0], sha256s_EPWFile_Job[0]);
                count_Refused += AddValidKeys(nodeSolarBatchItem, buildingSolarRadiationTile, buildingSolarRadiationResults, buildingSolarRadiationSolveOptions, keys);
                if (nodeSolarBatchItem.Results.Count > 0)
                {
                    nodeSolarBatchItems.Add(nodeSolarBatchItem);
                }
            }

            if (isOtherSolverVersion)
            {
                // Neither checked nor disputed: the server has only its own solver (D102).
                await nodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(workflowId, "SolverVersion", cancellationToken: cancellationToken);
                Serilog.Modify.Log("{Type}: the results of workflow {WorkflowId} were made with another solver version and are kept private", nameof(NodeStoreSolarRadiationServerStep), workflowId);
                return new NodeServerStepResult(result_Outputs.Outputs!, new NodeServerStepReport(0, 0, "SolverVersion"));
            }

            if (!await IsAgreedAsync(directory, workflowId, nodeSolarBatchItems, nodeSolarTolerances!, cancellationToken))
            {
                return new NodeServerStepResult(NodeJobReason.ResultMismatch);
            }

            long count_Stored = 0;
            foreach (NodeSolarBatchItem nodeSolarBatchItem in nodeSolarBatchItems)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Read at the moment of storing, so switching it off stops the very next write (D99).
                if (!await IsWriterAsync(nodeServerStepContext.UserId, cancellationToken) || !await nodePostgreSQLConverter.IsNodeWorkflowSharedDataAllowedAsync(workflowId, cancellationToken: cancellationToken))
                {
                    await nodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(workflowId, "SharedDataWriter", cancellationToken: cancellationToken);
                    Serilog.Modify.Log("{Type}: account {UserId} may not write shared data, so {Count} results of workflow {WorkflowId} were stored before the rest was kept private", nameof(NodeStoreSolarRadiationServerStep), nodeServerStepContext.UserId, count_Stored, workflowId);
                    return new NodeServerStepResult(result_Outputs.Outputs!, new NodeServerStepReport(count_Stored, count_Refused, "SharedDataWriter"));
                }

                count_Stored += await StoreAsync(directory, nodeSolarBatchItem, cancellationToken);
            }

            Serilog.Modify.Log("{Type}: workflow {WorkflowId} stored {Count} results, {Refused} were refused", nameof(NodeStoreSolarRadiationServerStep), workflowId, count_Stored, count_Refused);
            return new NodeServerStepResult(result_Outputs.Outputs!, new NodeServerStepReport(count_Stored, count_Refused));
        }

        // Keeps the results that belong to the tile of their job and hold possible values, and counts the others.
        private static long AddValidKeys(NodeSolarBatchItem nodeSolarBatchItem, BuildingSolarRadiationTile buildingSolarRadiationTile, List<BuildingSolarRadiationResult> buildingSolarRadiationResults, BuildingSolarRadiationSolveOptions buildingSolarRadiationSolveOptions, HashSet<(int CountyId, string Reference, double Radius)> keys)
        {
            List<double> radii = buildingSolarRadiationSolveOptions.Radii.SolarSolveRadii() ?? [];
            Dictionary<string, BuildingSolarRadiationTileBuilding> buildings = Buildings(buildingSolarRadiationTile);
            Dictionary<string, HashSet<string>> receivers = new(StringComparer.Ordinal);
            int countyId = buildingSolarRadiationTile.CountyId;

            long result = 0;
            for (int i = 0; i < buildingSolarRadiationResults.Count; i++)
            {
                BuildingSolarRadiationResult buildingSolarRadiationResult = buildingSolarRadiationResults[i];
                if (buildingSolarRadiationResult.Reference is not string reference
                    || buildingSolarRadiationResult.CountyId != countyId
                    || !radii.Contains(buildingSolarRadiationResult.Radius)
                    || !buildings.TryGetValue(reference, out BuildingSolarRadiationTileBuilding? building)
                    || (building.SolvedRadii.SolarSolveRadii() ?? []).Contains(buildingSolarRadiationResult.Radius))
                {
                    result++;
                    continue;
                }

                if (!receivers.TryGetValue(reference, out HashSet<string>? surfaceReferences))
                {
                    surfaceReferences = building.GetBuildingModel(true).TryPrepareSolarReceiver(buildingSolarRadiationSolveOptions.ReceiverCountMax, radii[^1], out Dictionary<string, Geometry.Spatial.Classes.Vector3D>? normals, out _, out _, out _)
                        ? [.. normals!.Keys]
                        : [];
                    receivers[reference] = surfaceReferences;
                }

                List<SurfaceSolarRadiation> surfaceSolarRadiations = buildingSolarRadiationResult.SurfaceSolarRadiations ?? [];
                HashSet<string> surfaceReferences_Result = new(StringComparer.Ordinal);
                if (surfaceSolarRadiations.Count == 0
                    || !surfaceSolarRadiations.TrueForAll(x => x.IsNodeSolarSurfaceValid() && surfaceReferences.Contains(x.Reference!) && surfaceReferences_Result.Add(x.Reference!))
                    || !keys.Add((countyId, reference, buildingSolarRadiationResult.Radius)))
                {
                    result++;
                    continue;
                }

                nodeSolarBatchItem.Results.Add(i, (reference, buildingSolarRadiationResult.Radius));
            }

            return result;
        }

        private static Dictionary<string, BuildingSolarRadiationTileBuilding> Buildings(BuildingSolarRadiationTile buildingSolarRadiationTile)
        {
            Dictionary<string, BuildingSolarRadiationTileBuilding> result = new(StringComparer.Ordinal);
            foreach (BuildingSolarRadiationTileBuilding building in buildingSolarRadiationTile.GetBuildings(false) ?? [])
            {
                if (building.Reference is string reference)
                {
                    result[reference] = building;
                }
            }

            return result;
        }

        // Solves a random sample of the buildings of each machine again and marks the machines that disagree.
        private async Task<bool> IsAgreedAsync(string directory, Guid workflowId, List<NodeSolarBatchItem> nodeSolarBatchItems, NodeSolarTolerances nodeSolarTolerances, CancellationToken cancellationToken)
        {
            // The sample is drawn only now, after the whole batch arrived, so a machine cannot know which buildings are checked.
            Dictionary<NodeSolarBatchItem, HashSet<string>> references_Sample = [];
            foreach (IGrouping<Guid, NodeSolarBatchItem> grouping in nodeSolarBatchItems.GroupBy(x => x.Source.NodeId ?? Guid.Empty))
            {
                List<(NodeSolarBatchItem NodeSolarBatchItem, string Reference)> buildings = [.. grouping.SelectMany(x => x.Results.Values.Select(y => y.Reference).Distinct(StringComparer.Ordinal).Select(y => (x, y)))];
                int count = Query.NodeSolarSampleCount(buildings.Count);
                for (int i = 0; i < count; i++)
                {
                    int index = RandomNumberGenerator.GetInt32(i, buildings.Count);
                    (buildings[i], buildings[index]) = (buildings[index], buildings[i]);
                    if (!references_Sample.TryGetValue(buildings[i].NodeSolarBatchItem, out HashSet<string>? references))
                    {
                        references_Sample[buildings[i].NodeSolarBatchItem] = references = new HashSet<string>(StringComparer.Ordinal);
                    }

                    references.Add(buildings[i].Reference);
                }
            }

            // Settings that cannot be read give the smallest share, never the largest (24 §7).
            long percent = (await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken))?.Find(x => x.Key == "steps.cpuPercent")?.Value ?? 5;
            int threadCount = Math.Max(1, (int)(Environment.ProcessorCount * percent / 100));

            Dictionary<Guid, (NodeSolarComparison NodeSolarComparison, Guid JobId)> comparisons = [];
            foreach (KeyValuePair<NodeSolarBatchItem, HashSet<string>> keyValuePair in references_Sample)
            {
                cancellationToken.ThrowIfCancellationRequested();

                NodeSolarBatchItem nodeSolarBatchItem = keyValuePair.Key;
                (BuildingSolarRadiationTileResult buildingSolarRadiationTileResult, BuildingSolarRadiationTile buildingSolarRadiationTile, BuildingSolarRadiationSolveOptions buildingSolarRadiationSolveOptions) = await ReadAsync(directory, nodeSolarBatchItem, cancellationToken);
                EPWFile ePWFile = await Query.NodeArtifactObjectAsync<EPWFile>(directory, nodeSolarBatchItem.Sha256_EPWFile, cancellationToken) ?? throw new InvalidOperationException("A weather file could not be read.");

                Dictionary<string, BuildingSolarRadiationTileBuilding> buildings = Buildings(buildingSolarRadiationTile);
                List<double> radii = buildingSolarRadiationSolveOptions.Radii.SolarSolveRadii() ?? [];
                List<BuildingSolarRadiationTileBuilding> buildings_Sample = [];
                foreach (string reference in keyValuePair.Value)
                {
                    BuildingSolarRadiationTileBuilding building = buildings[reference];
                    // Only the radii the machine sent are solved: the others count as already stored.
                    IEnumerable<double> radii_Solved = radii.Where(x => !nodeSolarBatchItem.Results.ContainsValue((reference, x)));
                    buildings_Sample.Add(new BuildingSolarRadiationTileBuilding(reference, building.GetBuildingModel(false), building.EPWFileId, radii_Solved, building.InputHashes));
                }

                buildingSolarRadiationSolveOptions.MaxDegreeOfParallelism = threadCount;
                BuildingSolarRadiationTile buildingSolarRadiationTile_Sample = new(buildingSolarRadiationTile.CountyId, buildings_Sample, buildingSolarRadiationTile.GetBuildingModels_Context(false));
                BuildingSolarRadiationTileResult buildingSolarRadiationTileResult_Server = buildingSolarRadiationTile_Sample.BuildingSolarRadiationTileResult(ePWFile, buildingSolarRadiationSolveOptions, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("A sample could not be solved.");

                Dictionary<(string Reference, double Radius), BuildingSolarRadiationResult> buildingSolarRadiationResults_Server = [];
                foreach (BuildingSolarRadiationResult buildingSolarRadiationResult in buildingSolarRadiationTileResult_Server.GetBuildingSolarRadiationResults(false) ?? [])
                {
                    buildingSolarRadiationResults_Server[(buildingSolarRadiationResult.Reference!, buildingSolarRadiationResult.Radius)] = buildingSolarRadiationResult;
                }

                Guid nodeId = nodeSolarBatchItem.Source.NodeId ?? Guid.Empty;
                if (!comparisons.TryGetValue(nodeId, out (NodeSolarComparison NodeSolarComparison, Guid JobId) comparison))
                {
                    comparison = (new NodeSolarComparison(), nodeSolarBatchItem.Source.JobId);
                }

                long count_Before = comparison.NodeSolarComparison.Count_Refused;
                foreach (BuildingSolarRadiationResult buildingSolarRadiationResult in ValidResults(buildingSolarRadiationTileResult, nodeSolarBatchItem))
                {
                    if (keyValuePair.Value.Contains(buildingSolarRadiationResult.Reference!))
                    {
                        buildingSolarRadiationResults_Server.TryGetValue((buildingSolarRadiationResult.Reference!, buildingSolarRadiationResult.Radius), out BuildingSolarRadiationResult? buildingSolarRadiationResult_Server);
                        comparison.NodeSolarComparison.CompareNodeSolarResults(buildingSolarRadiationResult, buildingSolarRadiationResult_Server, nodeSolarTolerances);
                    }
                }

                // The evidence names a job that really differed, not only the first one of the machine.
                if (count_Before == 0 && comparison.NodeSolarComparison.Count_Refused > 0)
                {
                    comparison.JobId = nodeSolarBatchItem.Source.JobId;
                }

                comparisons[nodeId] = comparison;
            }

            bool result = true;
            foreach (KeyValuePair<Guid, (NodeSolarComparison NodeSolarComparison, Guid JobId)> keyValuePair in comparisons)
            {
                if (!keyValuePair.Value.NodeSolarComparison.IsNodeSolarDisagreement(nodeSolarTolerances))
                {
                    continue;
                }

                result = false;
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the check of workflow {WorkflowId} disagrees with machine {NodeId}; nothing is stored", nameof(NodeStoreSolarRadiationServerStep), workflowId, keyValuePair.Key);
                if (keyValuePair.Key == Guid.Empty)
                {
                    continue;
                }

                NodeDisputeResult nodeDisputeResult = await nodePostgreSQLConverter.SetNodeDisputeAsync(keyValuePair.Key, keyValuePair.Value.JobId, workflowId, keyValuePair.Value.NodeSolarComparison.NodeDisputeEvidence(workflowId, keyValuePair.Value.JobId, GIS.Analytical.Solar.Constants.Default.SolarSolverVersion), cancellationToken: cancellationToken);
                if (nodeDisputeResult.Outcome == NodeTransitionOutcome.Undefined)
                {
                    throw new InvalidOperationException("The disputed machine could not be marked.");
                }

                if (nodeDisputeResult.Outcome == NodeTransitionOutcome.Done && nodeDisputeResult.IsOperatorOnly)
                {
                    nodeServiceState.RaiseAlarm($"{DiGi.Node.Constants.AlarmKey.MachineDisputed}.{keyValuePair.Key:N}", NodeEventSeverity.Decision, new JsonObject() { ["alarm"] = "a machine got its third dispute within 30 days; only you can clear it", ["machineName"] = nodeDisputeResult.MachineName ?? string.Empty });
                }
            }

            return result;
        }

        private async Task<bool> IsWriterAsync(int userId, CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return false;
            }

            try
            {
                return await userDirectory.IsSharedDataWriterAsync(userId, cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                // An answer that cannot be had means no (D99).
                Serilog.Modify.Log(exception, "{Type}: the switch of account {UserId} could not be read", nameof(NodeStoreSolarRadiationServerStep), userId);
                return false;
            }
        }

        // The artifacts of an item again; they passed the checks of the first pass.
        private static async Task<(BuildingSolarRadiationTileResult, BuildingSolarRadiationTile, BuildingSolarRadiationSolveOptions)> ReadAsync(string directory, NodeSolarBatchItem nodeSolarBatchItem, CancellationToken cancellationToken)
        {
            return (
                await Query.NodeArtifactObjectAsync<BuildingSolarRadiationTileResult>(directory, nodeSolarBatchItem.Source.Sha256, cancellationToken) ?? throw new InvalidOperationException("A result could not be read."),
                await Query.NodeArtifactObjectAsync<BuildingSolarRadiationTile>(directory, nodeSolarBatchItem.Sha256_Tile, cancellationToken) ?? throw new InvalidOperationException("A tile could not be read."),
                Create.NodeSolarSolveOptions(new NodeStepRequest(JsonNode.Parse(nodeSolarBatchItem.Source.InputJson) as JsonObject).ParametersJson) ?? throw new InvalidOperationException("The parameters of a job could not be read."));
        }

        // Writes the results of one tile. Only the surfaces come from the machine; everything that says what they are comes from the server.
        private async Task<long> StoreAsync(string directory, NodeSolarBatchItem nodeSolarBatchItem, CancellationToken cancellationToken)
        {
            (BuildingSolarRadiationTileResult buildingSolarRadiationTileResult, BuildingSolarRadiationTile buildingSolarRadiationTile, BuildingSolarRadiationSolveOptions buildingSolarRadiationSolveOptions) = await ReadAsync(directory, nodeSolarBatchItem, cancellationToken);

            int countyId = buildingSolarRadiationTile.CountyId;
            double radius_Max = (buildingSolarRadiationSolveOptions.Radii.SolarSolveRadii() ?? [0])[^1];
            Dictionary<string, BuildingSolarRadiationTileBuilding> buildings = Buildings(buildingSolarRadiationTile);

            List<BuildingSolarRadiationResult> buildingSolarRadiationResults = [];
            Dictionary<(long BuildingModelId, double Radius, int SolverVersion), string?> inputHashes = [];
            foreach (BuildingSolarRadiationResult buildingSolarRadiationResult in ValidResults(buildingSolarRadiationTileResult, nodeSolarBatchItem))
            {
                BuildingSolarRadiationTileBuilding building = buildings[buildingSolarRadiationResult.Reference!];
                DiGi.Analytical.Building.Classes.BuildingModel? buildingModel = building.GetBuildingModel(true);
                // Prepared as for a solve, which writes what the building says about itself.
                buildingModel.TryPrepareSolarReceiver(buildingSolarRadiationSolveOptions.ReceiverCountMax, radius_Max, out _, out _, out _, out _);
                if (building.EPWFileId is not int ePWFileId
                    || buildingModel.BuildingSolarRadiationResult(countyId, buildingSolarRadiationResult.Radius, ePWFileId, buildingSolarRadiationResult.SurfaceSolarRadiations) is not BuildingSolarRadiationResult buildingSolarRadiationResult_Server)
                {
                    continue;
                }

                buildingSolarRadiationResults.Add(new BuildingSolarRadiationResult(
                    buildingSolarRadiationResult_Server.Reference,
                    countyId,
                    buildingSolarRadiationResult_Server.BuildingModelId,
                    buildingSolarRadiationResult_Server.Radius,
                    buildingSolarRadiationResult_Server.SolverVersion,
                    buildingSolarRadiationResult_Server.WeatherSourceType,
                    buildingSolarRadiationResult_Server.WeatherSourceId,
                    buildingSolarRadiationResult_Server.WeatherPeriodStart,
                    buildingSolarRadiationResult_Server.WeatherPeriodEnd,
                    nodeSolarBatchItem.Source.Email,
                    DateTimeOffset.UtcNow,
                    buildingSolarRadiationResult_Server.SurfaceSolarRadiations));

                // Without a hash the column is emptied, so an old hash never stands beside a new result (D128).
                string? inputHash = null;
                building.InputHashes?.TryGetValue(DiGi.GIS.PostgreSQL.Solar.Query.SolarRadiusText(buildingSolarRadiationResult.Radius), out inputHash);
                inputHashes[(buildingSolarRadiationResult_Server.BuildingModelId, buildingSolarRadiationResult_Server.Radius, buildingSolarRadiationResult_Server.SolverVersion)] = inputHash;
            }

            if (buildingSolarRadiationResults.Count == 0)
            {
                return 0;
            }

            int? count = await buildingSolarRadiationPostgreSQLConverter!.UpdateAsync(countyId, buildingSolarRadiationResults, inputHashes, cancellationToken: cancellationToken);
            return count == buildingSolarRadiationResults.Count ? count.Value : throw new InvalidOperationException($"Only {count?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "none"} of {buildingSolarRadiationResults.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)} results of county part {countyId.ToString(System.Globalization.CultureInfo.InvariantCulture)} could be stored.");
        }

        // The results of an artifact that passed the checks of the first pass.
        private static IEnumerable<BuildingSolarRadiationResult> ValidResults(BuildingSolarRadiationTileResult buildingSolarRadiationTileResult, NodeSolarBatchItem nodeSolarBatchItem)
        {
            List<BuildingSolarRadiationResult> buildingSolarRadiationResults = buildingSolarRadiationTileResult.GetBuildingSolarRadiationResults(false) ?? [];
            return buildingSolarRadiationResults.Where((x, i) => nodeSolarBatchItem.Results.ContainsKey(i));
        }
    }
}
