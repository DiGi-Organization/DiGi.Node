using DiGi.EPW.Classes;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The step <c>server.gis.epw</c> (18 §7): the weather file of the station that the buildings of the given county parts belong to, as one artifact that every tile shares. It writes no shared data.
    /// <para>The solve takes one weather file for all tiles of a run. County parts whose buildings belong to several stations are therefore refused, never solved with a wrong station.</para>
    /// <para>It reads what the routes <c>gis/epwfile</c> and <c>gis/building2d</c> give to everybody without an account, so there is no permission to check.</para>
    /// </summary>
    public class NodeEPWServerStep : INodeServerStep
    {
        private const string name = "weather";

        private readonly Building2DPostgreSQLConverter? building2DPostgreSQLConverter;
        private readonly EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter;
        private readonly NodeArtifactDisk nodeArtifactDisk;
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeServiceState nodeServiceState;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEPWServerStep"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="building2DPostgreSQLConverter">The buildings, or null when the server has no GIS data.</param>
        /// <param name="ePWFilePostgreSQLConverter">The weather files, or null when the server has no GIS data.</param>
        public NodeEPWServerStep(NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeArtifactDisk nodeArtifactDisk, Building2DPostgreSQLConverter? building2DPostgreSQLConverter, EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServiceState = nodeServiceState;
            this.nodeArtifactDisk = nodeArtifactDisk;
            this.building2DPostgreSQLConverter = building2DPostgreSQLConverter;
            this.ePWFilePostgreSQLConverter = ePWFilePostgreSQLConverter;
        }

        /// <summary>
        /// Gets its name, its version and its one output, a weather file. It has no input.
        /// </summary>
        public PackageManifest PackageManifest { get; } = new(
            DiGi.Node.Constants.ServerStep.GISEPW,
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
            packagePorts_Output: [new PackagePort(name, NodeArtifactKind.Object, PackagePortCount.One, [typeof(EPWFile).FullName!], null)]);

        /// <summary>
        /// Gets the longest time one run may take.
        /// </summary>
        public TimeSpan Timeout => TimeSpan.FromMinutes(10);

        /// <summary>
        /// Finds the weather station of the buildings and stores its file.
        /// </summary>
        /// <param name="nodeServerStepContext">What it works on.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact of the weather file, or the reason why there is none.</returns>
        public async Task<NodeServerStepResult> ExecuteAsync(NodeServerStepContext nodeServerStepContext, CancellationToken cancellationToken)
        {
            if (Create.NodeBuildingTilesParameters(nodeServerStepContext.ParametersJson) is not NodeBuildingTilesParameters nodeBuildingTilesParameters)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the parameters of workflow {WorkflowId} are not valid", nameof(NodeEPWServerStep), nodeServerStepContext.WorkflowId);
                return new NodeServerStepResult(NodeJobReason.ParametersRefused);
            }

            if (building2DPostgreSQLConverter is null || ePWFilePostgreSQLConverter is null)
            {
                throw new InvalidOperationException("The server has no GIS data: the extension gis is not loaded or has no connection.");
            }

            List<(int Id, double X, double Y)> ePWFileLocations = await ePWFilePostgreSQLConverter.GetEPWFileLocationsAsync(cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The weather stations could not be read.");
            SortedSet<int> ePWFileIds = [];
            foreach (int countyId in nodeBuildingTilesParameters.CountyIds)
            {
                List<Building2DCentroid> building2DCentroids = await building2DPostgreSQLConverter.GetBuilding2DCentroidsByCountyIdAsync(countyId, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The buildings could not be read.");
                ePWFileIds.UnionWith(ePWFileLocations.EPWFileIds(building2DCentroids));
            }

            if (ePWFileIds.Count != 1)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: workflow {WorkflowId} needs one weather station and its buildings have {Count} ({EPWFileIds})", nameof(NodeEPWServerStep), nodeServerStepContext.WorkflowId, ePWFileIds.Count, string.Join(", ", ePWFileIds.Select(x => x.ToString(CultureInfo.InvariantCulture))));
                return new NodeServerStepResult(NodeJobReason.ParametersRefused);
            }

            EPWFile ePWFile = await ePWFilePostgreSQLConverter.GetEPWFileByIdAsync(ePWFileIds.Min, cancellationToken: cancellationToken) ?? throw new InvalidOperationException("The weather file could not be read.");
            (string? sha256, NodeJobReason nodeJobReason) = await nodePostgreSQLConverter.StoreNodeArtifactAsync(nodeServiceState, nodeArtifactDisk, nodeServerStepContext, ePWFile, Query.ServerUploadTypeNames(), cancellationToken);
            return sha256 is null ? new NodeServerStepResult(nodeJobReason) : new NodeServerStepResult(new Dictionary<string, List<string>>() { [name] = [sha256] });
        }
    }
}
