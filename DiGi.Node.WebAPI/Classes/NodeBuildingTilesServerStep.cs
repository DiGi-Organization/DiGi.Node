using DiGi.EPW.Classes;
using DiGi.GIS.PostgreSQL;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The step <c>server.gis.buildingtiles</c> (18 §7): the buildings of county parts in tiles, one artifact for each, with every model that can shade them and the input hash of each building. It writes no shared data.
    /// <para>The tiles are read one after the other, so only one is in memory. The same data gives the same artifacts, so a step that starts again after a restart stores nothing twice.</para>
    /// <para>It reads what the routes <c>gis/building2d</c>, <c>gis/buildingmodel</c>, <c>gis/buildingsolarradiation</c> and <c>gis/epwfile</c> give to everybody without an account, so there is no permission to check. When one of them asks for a permission, this step has to ask the same for <see cref="NodeServerStepContext.UserId"/>.</para>
    /// </summary>
    public class NodeBuildingTilesServerStep : INodeSourceServerStep
    {
        private const string name = "tiles";

        private readonly Building2DPostgreSQLConverter? building2DPostgreSQLConverter;
        private readonly BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter;
        private readonly BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter;
        private readonly EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter;
        private readonly NodeArtifactDisk nodeArtifactDisk;
        private readonly NodeResultOverviewCache nodeResultOverviewCache;
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeServiceState nodeServiceState;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBuildingTilesServerStep"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="building2DPostgreSQLConverter">The buildings, or null when the server has no GIS data.</param>
        /// <param name="buildingModelPostgreSQLConverter">The building models, or null when the server has no GIS data.</param>
        /// <param name="buildingSolarRadiationPostgreSQLConverter">The stored results, or null when the server has no GIS data.</param>
        /// <param name="ePWFilePostgreSQLConverter">The weather files, or null when the server has no GIS data.</param>
        /// <param name="nodeResultOverviewCache">The comparisons of stored results made for the overview.</param>
        public NodeBuildingTilesServerStep(NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeArtifactDisk nodeArtifactDisk, Building2DPostgreSQLConverter? building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter, BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter, EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter, NodeResultOverviewCache nodeResultOverviewCache)
        {
            this.nodeResultOverviewCache = nodeResultOverviewCache;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServiceState = nodeServiceState;
            this.nodeArtifactDisk = nodeArtifactDisk;
            this.building2DPostgreSQLConverter = building2DPostgreSQLConverter;
            this.buildingModelPostgreSQLConverter = buildingModelPostgreSQLConverter;
            this.buildingSolarRadiationPostgreSQLConverter = buildingSolarRadiationPostgreSQLConverter;
            this.ePWFilePostgreSQLConverter = ePWFilePostgreSQLConverter;
        }

        /// <summary>
        /// Gets its name, its version and its one output, a collection of tiles. It has no input.
        /// </summary>
        public PackageManifest PackageManifest { get; } = new(
            DiGi.Node.Constants.ServerStep.GISBuildingTiles,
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
            packagePorts_Output: [new PackagePort(name, NodeArtifactKind.Object, PackagePortCount.Many, [typeof(BuildingSolarRadiationTile).FullName!], null)]);

        /// <summary>
        /// Gets the longest time one run may take. No other server step runs meanwhile.
        /// </summary>
        public TimeSpan Timeout => TimeSpan.FromMinutes(60);

        /// <inheritdoc/>
        public async Task<NodeSourceCount?> CountAsync(string parametersJson, CancellationToken cancellationToken)
        {
            if (Create.NodeBuildingTilesParameters(parametersJson) is not NodeBuildingTilesParameters nodeBuildingTilesParameters)
            {
                return null;
            }

            (List<(int CountyId, Dictionary<string, List<double>> Radii_ByReference)> tiles, _, _) = await TilesAsync(nodeBuildingTilesParameters, true, cancellationToken);

            return new NodeSourceCount(tiles.Count, tiles.Sum(x => (long)x.Radii_ByReference.Count));
        }

        /// <summary>
        /// Reads the tiles and stores each; for a trial run only a few of them, one small, one middle and one large.
        /// </summary>
        /// <param name="nodeServerStepContext">What it works on.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifacts of the tiles, none when every building has its results, or the reason why there are none.</returns>
        public async Task<NodeServerStepResult> ExecuteAsync(NodeServerStepContext nodeServerStepContext, CancellationToken cancellationToken)
        {
            if (Create.NodeBuildingTilesParameters(nodeServerStepContext.ParametersJson) is not NodeBuildingTilesParameters nodeBuildingTilesParameters)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the parameters of workflow {WorkflowId} are not valid", nameof(NodeBuildingTilesServerStep), nodeServerStepContext.WorkflowId);
                return new NodeServerStepResult(NodeJobReason.ParametersRefused);
            }

            const int solverVersion = GIS.Analytical.Solar.Constants.Default.SolarSolverVersion;

            ThrowIfNoData();

            // The whole walk first: a run that is too large or has several weather stations ends before a tile is built. Only with the missing and changed ones does the walk read models.
            (List<(int CountyId, Dictionary<string, List<double>> Radii_ByReference)> tiles, SortedSet<int> ePWFileIds, List<(int Id, double X, double Y)> ePWFileLocations) = await TilesAsync(nodeBuildingTilesParameters, false, cancellationToken);
            if (nodeServerStepContext.IsTrial)
            {
                long trialElements = (await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeServerStepContext.UserId, cancellationToken: cancellationToken))?.Find(x => x.Key == "trial.elements")?.Value ?? throw new InvalidOperationException("The settings could not be read.");
                List<long> unitCounts = [.. tiles.Select(x => (long)x.Radii_ByReference.Count)];
                tiles = [.. DiGi.Node.Query.NodeTrialElements(unitCounts, (int)trialElements).Select(x => tiles[x])];
            }

            if (tiles.Count == 0)
            {
                return new NodeServerStepResult(new Dictionary<string, List<string>>() { [name] = [] });
            }

            if (ePWFileIds.Count != 1)
            {
                return RefuseStations(ePWFileIds);
            }

            // The map over the tiles would be refused with the same reason, but only after all of them were read and stored.
            long jobCountMax = (await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeServerStepContext.UserId, cancellationToken: cancellationToken))?.Find(x => x.Key == "workflows.maxJobsPerStep")?.Value ?? throw new InvalidOperationException("The settings could not be read.");
            if (tiles.Count > jobCountMax)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: workflow {WorkflowId} would make {TileCount} tiles, and {JobCountMax} are allowed", nameof(NodeBuildingTilesServerStep), nodeServerStepContext.WorkflowId, tiles.Count, jobCountMax);
                return new NodeServerStepResult(NodeJobReason.FanOutLimitExceeded);
            }

            // So would the space its jobs reserve. An answer that cannot be had stops nothing: the map checks it again.
            if (nodeServerStepContext.StepId is string stepId && await nodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(nodeServerStepContext.WorkflowId, $"{stepId}.{name}", tiles.Count, cancellationToken: cancellationToken) == false)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the jobs over the {TileCount} tiles of workflow {WorkflowId} would reserve more than the account may store", nameof(NodeBuildingTilesServerStep), tiles.Count, nodeServerStepContext.WorkflowId);
                return new NodeServerStepResult(NodeJobReason.QuotaExceeded);
            }

            int ePWFileId = ePWFileIds.Min;
            EPWFile ePWFile = await ePWFilePostgreSQLConverter.GetEPWFileByIdAsync(ePWFileId, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The weather file could not be read.");
            Dictionary<int, string?> contentHashes_EPWFile = new() { [ePWFileId] = ePWFile.ToJsonObject().CanonicalContentHash() };

            List<string> typeNames = [.. Query.ServerUploadTypeNames(), typeof(BuildingSolarRadiationTileBuilding).FullName!];
            List<string> sha256s = [];
            foreach ((int countyId, Dictionary<string, List<double>> radii_ByReference) in tiles)
            {
                cancellationToken.ThrowIfCancellationRequested();

                BuildingSolarRadiationTile buildingSolarRadiationTile = await building2DPostgreSQLConverter.BuildingSolarRadiationTileAsync(
                    buildingModelPostgreSQLConverter,
                    countyId,
                    radii_ByReference,
                    nodeBuildingTilesParameters.Radii,
                    nodeBuildingTilesParameters.ReceiverCountMax,
                    ePWFileLocations,
                    contentHashes_EPWFile,
                    solverVersion,
                    cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The building models of a tile could not be read.");

                // The middle of a model may lie nearer to another station than the centroid of its building.
                SortedSet<int> ePWFileIds_Tile = [.. (buildingSolarRadiationTile.GetBuildings(false) ?? []).Select(x => x.EPWFileId).OfType<int>()];
                if (ePWFileIds_Tile.Any(x => x != ePWFileId))
                {
                    ePWFileIds_Tile.Add(ePWFileId);
                    return RefuseStations(ePWFileIds_Tile);
                }

                (string? sha256, NodeJobReason nodeJobReason) = await nodePostgreSQLConverter.StoreNodeArtifactAsync(nodeServiceState, nodeArtifactDisk, nodeServerStepContext, buildingSolarRadiationTile, typeNames, cancellationToken);
                if (sha256 is null)
                {
                    return new NodeServerStepResult(nodeJobReason);
                }

                sha256s.Add(sha256);
            }

            Serilog.Modify.Log("{Type}: {TileCount} tiles with {BuildingCount} buildings for workflow {WorkflowId}", nameof(NodeBuildingTilesServerStep), sha256s.Count, tiles.Sum(x => x.Radii_ByReference.Count), nodeServerStepContext.WorkflowId);
            return new NodeServerStepResult(new Dictionary<string, List<string>>() { [name] = sha256s });

            NodeServerStepResult RefuseStations(SortedSet<int> ePWFileIds_Refused)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: workflow {WorkflowId} needs one weather station and its buildings have {Count} ({EPWFileIds})", nameof(NodeBuildingTilesServerStep), nodeServerStepContext.WorkflowId, ePWFileIds_Refused.Count, string.Join(", ", ePWFileIds_Refused.Select(x => x.ToString(CultureInfo.InvariantCulture))));
                return new NodeServerStepResult(NodeJobReason.ParametersRefused);
            }
        }

        [MemberNotNull(nameof(building2DPostgreSQLConverter), nameof(buildingModelPostgreSQLConverter), nameof(buildingSolarRadiationPostgreSQLConverter), nameof(ePWFilePostgreSQLConverter))]
        private void ThrowIfNoData()
        {
            if (building2DPostgreSQLConverter is null || buildingModelPostgreSQLConverter is null || buildingSolarRadiationPostgreSQLConverter is null || ePWFilePostgreSQLConverter is null)
            {
                throw new InvalidOperationException("The server has no GIS data: the extension gis is not loaded or has no connection.");
            }
        }

        // The tiles a run would have, with their buildings and radii, and the weather stations of their county parts. The count and the run take them from here, so the two cannot disagree (25 §3.2).
        // Only "missing or changed" lets them differ: the run compares the models, which takes too long for a count. The count takes the comparison of the overview, or counts all that may have changed.
        private async Task<(List<(int CountyId, Dictionary<string, List<double>> Radii_ByReference)> Tiles, SortedSet<int> EPWFileIds, List<(int Id, double X, double Y)> EPWFileLocations)> TilesAsync(NodeBuildingTilesParameters nodeBuildingTilesParameters, bool isCount, CancellationToken cancellationToken)
        {
            ThrowIfNoData();

            const int solverVersion = GIS.Analytical.Solar.Constants.Default.SolarSolverVersion;
            List<(int Id, double X, double Y)> ePWFileLocations = await ePWFilePostgreSQLConverter.GetEPWFileLocationsAsync(cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The weather stations could not be read.");

            SortedSet<int> ePWFileIds = [];
            List<(int CountyId, Dictionary<string, List<double>> Radii_ByReference)> tiles = [];
            foreach (int countyId in nodeBuildingTilesParameters.CountyIds)
            {
                List<Building2DCentroid> building2DCentroids = await building2DPostgreSQLConverter.GetBuilding2DCentroidsByCountyIdAsync(countyId, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The buildings could not be read.");
                if (building2DCentroids.Count == 0)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: county part {CountyId} has no buildings", nameof(NodeBuildingTilesServerStep), countyId);
                    continue;
                }

                ePWFileIds.UnionWith(ePWFileLocations.EPWFileIds(building2DCentroids));

                Dictionary<string, List<double>> radii_ByReference = await RadiiAsync(countyId, building2DCentroids) ?? throw new InvalidOperationException("The stored results could not be read.");
                foreach (List<string> references in building2DCentroids.Where(x => x.Reference is not null && radii_ByReference.ContainsKey(x.Reference)).SolarSolveTiles(nodeBuildingTilesParameters.TileSize, nodeBuildingTilesParameters.BuildingCountMax) ?? [])
                {
                    tiles.Add((countyId, references.ToDictionary(x => x, x => radii_ByReference[x])));
                }
            }

            return (tiles, ePWFileIds, ePWFileLocations);

            async Task<Dictionary<string, List<double>>?> RadiiAsync(int countyId, List<Building2DCentroid> building2DCentroids)
            {
                if (nodeBuildingTilesParameters.Selection != BuildingSelection.MissingOrChanged)
                {
                    return await buildingSolarRadiationPostgreSQLConverter.PendingSolarRadiiAsync(building2DCentroids, countyId, nodeBuildingTilesParameters.Radii, solverVersion, nodeBuildingTilesParameters.Selection == BuildingSelection.Missing, cancellationToken: cancellationToken);
                }

                if (!isCount)
                {
                    Dictionary<string, Dictionary<double, BuildingSolarRadiationState>>? states = await building2DPostgreSQLConverter.BuildingSolarRadiationStatesAsync(
                        buildingModelPostgreSQLConverter,
                        buildingSolarRadiationPostgreSQLConverter,
                        ePWFilePostgreSQLConverter,
                        building2DCentroids,
                        countyId,
                        nodeBuildingTilesParameters.Radii,
                        nodeBuildingTilesParameters.ReceiverCountMax,
                        solverVersion,
                        cancellationToken: cancellationToken);
                    return states.PendingSolarRadii(nodeBuildingTilesParameters.IncludeUnknownAge);
                }

                if (nodeResultOverviewCache.TryGet(nodeBuildingTilesParameters.NodeResultOverviewKey(countyId), out Dictionary<string, Dictionary<double, BuildingSolarRadiationState>>? states_Cached, out _))
                {
                    return states_Cached.PendingSolarRadii(nodeBuildingTilesParameters.IncludeUnknownAge);
                }

                Dictionary<(string Reference, double Radius), List<string?>>? inputHashes = await buildingSolarRadiationPostgreSQLConverter.GetInputHashesAsync(countyId, nodeBuildingTilesParameters.Radii, solverVersion, cancellationToken: cancellationToken);
                return inputHashes.PendingSolarRadii(building2DCentroids, nodeBuildingTilesParameters.Radii, nodeBuildingTilesParameters.IncludeUnknownAge);
            }
        }
    }
}
