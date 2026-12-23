using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Receives one part of an upload into a file and unpacks it on the way through one small buffer, keeping none of the unpacked bytes (18 §4.2). It stops at the first limit it passes, so a gzip bomb takes no more than its compressed size.
        /// <para>A part must be one complete gzip stream. .NET reads a stream that is cut off without an error, so the size at its end is compared with what was unpacked.</para>
        /// </summary>
        /// <param name="stream">The body of the request.</param>
        /// <param name="path">The file to write, which must not exist. The caller deletes it when the part is refused.</param>
        /// <param name="number">The number of the part.</param>
        /// <param name="maxStoredBytes">The most compressed bytes that are taken.</param>
        /// <param name="maxContentBytes">The most unpacked bytes that are taken.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The part, or why it was refused.</returns>
        public static async Task<NodeArtifactPartReceipt> ReceiveNodeArtifactPartAsync(this Stream stream, string path, int number, long maxStoredBytes, long maxContentBytes, CancellationToken cancellationToken = default)
        {
            await using FileStream fileStream = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);
            await using NodeArtifactPartStream nodeArtifactPartStream = new(stream, fileStream, maxStoredBytes);

            byte[] buffer = new byte[64 * 1024];
            long contentBytes = 0;
            string? message = null;
            try
            {
                await using GZipStream gZipStream = new(nodeArtifactPartStream, CompressionMode.Decompress, leaveOpen: true);
                int read;
                while ((read = await gZipStream.ReadAsync(buffer, cancellationToken)) != 0)
                {
                    contentBytes += read;
                    if (contentBytes > maxContentBytes)
                    {
                        return new NodeArtifactPartReceipt(null, "The unpacked content is larger than allowed.", true);
                    }
                }
            }
            catch (InvalidDataException)
            {
                message = "The part is not a gzip stream.";
            }

            // What follows the gzip stream was not read by it.
            while (message is null && await nodeArtifactPartStream.ReadAsync(buffer, cancellationToken) != 0)
            {
            }

            if (nodeArtifactPartStream.IsTooLarge)
            {
                return new NodeArtifactPartReceipt(null, "The part is larger than allowed.", true);
            }

            if (message is not null || nodeArtifactPartStream.Count == 0 || nodeArtifactPartStream.LastBytes != unchecked((uint)contentBytes))
            {
                return new NodeArtifactPartReceipt(null, message ?? "The part is not one complete gzip stream.");
            }

            await fileStream.FlushAsync(cancellationToken);
            return new NodeArtifactPartReceipt(new NodeArtifactPart(number, nodeArtifactPartStream.Count, contentBytes, nodeArtifactPartStream.Sha256()));
        }
    }
}
