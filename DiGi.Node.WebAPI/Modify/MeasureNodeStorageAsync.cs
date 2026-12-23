using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Measures the room for artifacts (18 §4.6) and keeps the answer in the state of the service, where a claim reads it.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk.</param>
        /// <param name="nodeSettingResults">The settings of the service, or null.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The state, or Undefined without a folder or when the disk or the database gives no answer; the state kept before stays then.</returns>
        public static async Task<NodeStorageState> MeasureNodeStorageAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeArtifactDisk nodeArtifactDisk, List<NodeSettingResult>? nodeSettingResults, CancellationToken cancellationToken = default)
        {
            if (nodeSettingResults is null
                || Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory) is not string directory
                || nodeArtifactDisk.Space(directory) is not (long freeBytes, long totalBytes)
                || await nodePostgreSQLConverter.NodeArtifactBytesAsync(cancellationToken: cancellationToken) is not long usedBytes)
            {
                return NodeStorageState.Undefined;
            }

            NodeStorageState result = DiGi.Node.Query.NodeStorageState(
                usedBytes,
                freeBytes,
                totalBytes,
                nodeSettingResults.Find(x => x.Key == "artifacts.totalGB")?.Value ?? 100,
                nodeSettingResults.Find(x => x.Key == "artifacts.floorGB")?.Value ?? 50,
                nodeSettingResults.Find(x => x.Key == "artifacts.floorPercent")?.Value ?? 10);

            if (result != nodeServiceState.StorageState && result != NodeStorageState.Available)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the storage of the artifacts is {State}", nameof(MeasureNodeStorageAsync), result.ToString());
            }

            nodeServiceState.StorageState = result;
            return result;
        }
    }
}
