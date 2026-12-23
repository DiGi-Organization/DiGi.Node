using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes the uploads nobody finishes any more, and then every folder of an upload that has no unfinished row: of those just deleted, of a deleted account (05 §1.2) and what a stopped server left behind (18 §4.2).
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="directory">The folder of the artifacts, or null when none is configured; the rows are deleted then, too.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of deleted folders; none when the rows could not be read.</returns>
        public static async Task<int> SweepNodeArtifactUploadsAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, string? directory, CancellationToken cancellationToken = default)
        {
            await nodePostgreSQLConverter.DeleteExpiredNodeArtifactUploadsAsync(cancellationToken: cancellationToken);

            string? directory_Uploads = directory is null ? null : Query.ArtifactUploadDirectory(directory);
            if (directory_Uploads is null || !Directory.Exists(directory_Uploads))
            {
                return 0;
            }

            List<Guid> uploadIds = [];
            foreach (string path in Directory.EnumerateDirectories(directory_Uploads))
            {
                // Taking a collection apart ends within minutes; what is a day old was left by a stopped server.
                if (Path.GetFileName(path).StartsWith(Constants.DirectoryName.SplitPrefix, StringComparison.Ordinal))
                {
                    if (Directory.GetCreationTimeUtc(path) < DateTime.UtcNow.AddDays(-1))
                    {
                        try
                        {
                            Directory.Delete(path, true);
                        }
                        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                        {
                            Serilog.Modify.Log(exception, "{Method}: {Path} could not be deleted", nameof(SweepNodeArtifactUploadsAsync), path);
                        }
                    }

                    continue;
                }

                if (Guid.TryParseExact(Path.GetFileName(path), "N", out Guid uploadId))
                {
                    uploadIds.Add(uploadId);
                }
            }

            // The rows are read after the folders: a row is always there before its folder.
            if (uploadIds.Count == 0 || await nodePostgreSQLConverter.ExistingNodeArtifactUploadIdsAsync(uploadIds, cancellationToken: cancellationToken) is not List<Guid> uploadIds_Existing)
            {
                return 0;
            }

            return uploadIds.Except(uploadIds_Existing).Count(x => DeleteNodeArtifactUploadDirectory(directory!, x));
        }
    }
}
