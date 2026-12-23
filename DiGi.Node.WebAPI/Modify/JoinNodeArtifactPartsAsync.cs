using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Joins the parts of an upload into one file. Joined gzip streams are a gzip file again (RFC 1952 §2.2).
        /// </summary>
        /// <param name="paths">The files of the parts in their order.</param>
        /// <param name="path">The file to write, which must not exist.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The SHA-256 and the size of the joined file.</returns>
        public static async Task<(string StoredSha256, long StoredBytes)> JoinNodeArtifactPartsAsync(IEnumerable<string> paths, string path, CancellationToken cancellationToken = default)
        {
            using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            await using FileStream fileStream = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);

            byte[] buffer = new byte[81920];
            long storedBytes = 0;
            foreach (string path_Part in paths)
            {
                await using FileStream fileStream_Part = new(path_Part, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
                int read;
                while ((read = await fileStream_Part.ReadAsync(buffer, cancellationToken)) != 0)
                {
                    incrementalHash.AppendData(buffer, 0, read);
                    await fileStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    storedBytes += read;
                }
            }

            await fileStream.FlushAsync(cancellationToken);
            return (System.Convert.ToHexStringLower(incrementalHash.GetHashAndReset()), storedBytes);
        }
    }
}
