using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads which buildings the objects of a job's inputs list (25 §5.2): every object with a whole number <c>CountyId</c> and a list <c>Buildings</c> of objects with a <c>Reference</c>, as a tile of the server is.
        /// <para>Only these members are read, so the server holds no knowledge of the types.</para>
        /// </summary>
        /// <param name="directory">The folder of the artifacts.</param>
        /// <param name="sha256s">The artifacts of objects the job read.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The buildings, empty when no input lists any, or null when an input is not stored.</returns>
        public static async Task<HashSet<(int CountyId, string Reference)>?> NodeMapInputKeysAsync(string directory, IEnumerable<string> sha256s, CancellationToken cancellationToken = default)
        {
            HashSet<(int CountyId, string Reference)> result = [];
            foreach (string sha256 in sha256s)
            {
                if (ArtifactPath(directory, sha256) is not string path || !File.Exists(path))
                {
                    return null;
                }

                await using FileStream fileStream = File.OpenRead(path);
                await using GZipStream gZipStream = new(fileStream, CompressionMode.Decompress);
                using JsonDocument jsonDocument = await JsonDocument.ParseAsync(gZipStream, cancellationToken: cancellationToken);

                JsonElement jsonElement_Root = jsonDocument.RootElement;
                IEnumerable<JsonElement> jsonElements = jsonElement_Root.ValueKind == JsonValueKind.Array ? jsonElement_Root.EnumerateArray() : [jsonElement_Root];
                foreach (JsonElement jsonElement in jsonElements)
                {
                    if (jsonElement.ValueKind != JsonValueKind.Object
                        || !jsonElement.TryGetProperty("CountyId", out JsonElement jsonElement_CountyId) || jsonElement_CountyId.ValueKind != JsonValueKind.Number || !jsonElement_CountyId.TryGetInt32(out int countyId)
                        || !jsonElement.TryGetProperty("Buildings", out JsonElement jsonElement_Buildings) || jsonElement_Buildings.ValueKind != JsonValueKind.Array)
                    {
                        continue;
                    }

                    foreach (JsonElement jsonElement_Building in jsonElement_Buildings.EnumerateArray())
                    {
                        if (jsonElement_Building.ValueKind == JsonValueKind.Object && jsonElement_Building.TryGetProperty("Reference", out JsonElement jsonElement_Reference) && jsonElement_Reference.ValueKind == JsonValueKind.String && jsonElement_Reference.GetString() is string reference)
                        {
                            result.Add((countyId, reference));
                        }
                    }
                }
            }

            return result;
        }
    }
}
