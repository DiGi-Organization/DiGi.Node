using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Checks the map file a job gave as its result is stored (25 §5.2) and counts its rows.
        /// </summary>
        /// <param name="directory">The folder of the artifacts, or null when it is not known.</param>
        /// <param name="nodeJobMap">The declaration, the file and the inputs of the job.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of rows, or what is wrong with the file.</returns>
        public static async Task<(int RowCount, string? Message)> NodeJobMapRowCountAsync(string? directory, NodeJobMap nodeJobMap, CancellationToken cancellationToken = default)
        {
            if (directory is null || nodeJobMap.Sha256 is not string sha256)
            {
                return (0, "The map file of the job is not stored.");
            }

            HashSet<(int CountyId, string Reference)>? keys = await NodeMapInputKeysAsync(directory, nodeJobMap.Sha256s_Input, cancellationToken);
            if (keys is null)
            {
                return (0, "An input of the job is not stored, so its map file cannot be checked.");
            }

            List<string> columns = (nodeJobMap.PackageMap.Values ?? []).Select(x => x.Column!).ToList();
            (List<NodeMapRow>? nodeMapRows, string? message) = await NodeMapFileRowsAsync(directory, sha256, columns, null, keys, cancellationToken);

            return nodeMapRows is null ? (0, message ?? "The map file of the job is not stored.") : (nodeMapRows.Count, null);
        }
    }
}
