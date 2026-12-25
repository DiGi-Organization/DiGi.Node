using DiGi.Node.Classes;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads a stored map file by the strict rules of <see cref="DiGi.Node.Create.NodeMapRows"/>.
        /// </summary>
        /// <param name="directory">The folder of the artifacts.</param>
        /// <param name="sha256">The artifact of the file.</param>
        /// <param name="columns">The columns the manifest declares.</param>
        /// <param name="column">The column whose values the rows hold; null for the first one.</param>
        /// <param name="keys">The buildings of the job's input; null when the file was checked against them before.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The rows, or null with the rule the file breaks; null without a message when the file is not stored.</returns>
        public static async Task<(List<NodeMapRow>? NodeMapRows, string? Message)> NodeMapFileRowsAsync(string directory, string sha256, IReadOnlyList<string> columns, string? column, HashSet<(int CountyId, string Reference)>? keys, CancellationToken cancellationToken = default)
        {
            if (ArtifactPath(directory, sha256) is not string path || !File.Exists(path))
            {
                return (null, null);
            }

            await using FileStream fileStream = File.OpenRead(path);
            await using GZipStream gZipStream = new(fileStream, CompressionMode.Decompress);
            using StreamReader streamReader = new(gZipStream, Encoding.UTF8);

            cancellationToken.ThrowIfCancellationRequested();
            List<NodeMapRow>? result = DiGi.Node.Create.NodeMapRows(streamReader, columns, column, keys, DiGi.Node.Constants.Limit.MapRows, out string? message);

            return (result, message);
        }
    }
}
