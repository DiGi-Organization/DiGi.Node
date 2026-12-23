using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Takes a stored collection of objects apart: each element becomes an artifact of one element with exactly the text it has in the collection, so an equal element has the same id in every collection (18 §4.1, §5.2).
        /// <para>The elements are read as text, one at a time. No type is looked up and no object is made.</para>
        /// </summary>
        /// <param name="path">The file of the collection.</param>
        /// <param name="directory">The folder to write the elements to. It is made when it is missing.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The elements in their order, equal ones each time; null when the file is gone or cannot be read as a collection.</returns>
        public static async Task<List<NodeWorkflowElement>?> SplitNodeArtifactAsync(string? path, string directory, CancellationToken cancellationToken = default)
        {
            if (path is null)
            {
                return null;
            }

            FileStream fileStream;
            try
            {
                fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the file {Path} is gone", nameof(SplitNodeArtifactAsync), path);
                return null;
            }

            Directory.CreateDirectory(directory);

            List<NodeWorkflowElement> result = [];
            Dictionary<string, NodeWorkflowElement> dictionary = new(StringComparer.Ordinal);
            await using (fileStream)
            {
                await using GZipStream gZipStream = new(fileStream, CompressionMode.Decompress);
                try
                {
                    await foreach (JsonElement jsonElement in JsonSerializer.DeserializeAsyncEnumerable<JsonElement>(gZipStream, cancellationToken: cancellationToken))
                    {
                        string? typeName = jsonElement.ValueKind == JsonValueKind.Object && jsonElement.TryGetProperty(Core.Constants.Serialization.PropertyName.Type, out JsonElement jsonElement_Type) && jsonElement_Type.ValueKind == JsonValueKind.String ? jsonElement_Type.GetString() : null;
                        if (DiGi.Node.Query.TypeNames(typeName) is not { Count: > 0 } typeNames)
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: an element of {Path} has no type", nameof(SplitNodeArtifactAsync), path);
                            return null;
                        }

                        byte[] bytes = [(byte)'[', .. JsonMarshal.GetRawUtf8Value(jsonElement), (byte)']'];
                        string sha256 = System.Convert.ToHexStringLower(SHA256.HashData([.. "digi-object\n"u8, .. bytes]));
                        if (!dictionary.TryGetValue(sha256, out NodeWorkflowElement? nodeWorkflowElement))
                        {
                            using MemoryStream memoryStream = new();
                            using (GZipStream gZipStream_Element = new(memoryStream, CompressionLevel.Fastest, true))
                            {
                                gZipStream_Element.Write(bytes);
                            }

                            byte[] bytes_Stored = memoryStream.ToArray();
                            string path_Element = Path.Combine(directory, sha256 + ".gz");
                            await File.WriteAllBytesAsync(path_Element, bytes_Stored, cancellationToken);

                            nodeWorkflowElement = new NodeWorkflowElement(sha256, typeNames[0], System.Convert.ToHexStringLower(SHA256.HashData(bytes_Stored)), bytes_Stored.Length, bytes.Length, path_Element);
                            dictionary[sha256] = nodeWorkflowElement;
                        }

                        result.Add(nodeWorkflowElement);
                    }
                }
                catch (Exception exception) when (exception is JsonException or InvalidDataException)
                {
                    // It was checked when it was uploaded, so the file was damaged since.
                    Serilog.Modify.Log(exception, "{Method}: the file {Path} cannot be read", nameof(SplitNodeArtifactAsync), path);
                    return null;
                }
            }

            return result;
        }
    }
}
