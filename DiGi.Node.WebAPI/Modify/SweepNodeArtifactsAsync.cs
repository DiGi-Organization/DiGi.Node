using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes the artifacts whose time is over: first the hold of each account, then the files nobody holds any more (18 §4.3). Nothing goes before its time, also when space is short.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="directory">The folder of the artifacts, or null when none is configured; no file and no artifact is deleted then.</param>
        /// <param name="isFull">True for the daily work: every date is reckoned anew and every folder is looked through, also for files without a row.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of artifacts deleted.</returns>
        public static async Task<int> SweepNodeArtifactsAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, string? directory, bool isFull, CancellationToken cancellationToken = default)
        {
            List<string>? sha256s = await nodePostgreSQLConverter.DeleteExpiredNodeArtifactReferencesAsync(isFull, cancellationToken: cancellationToken);

            // A folder that is not there now, for example on a disk that is not connected, does not mean that its files are gone.
            if (sha256s is null || directory is null || !Directory.Exists(directory))
            {
                return 0;
            }

            int result = 0;
            IEnumerable<string> prefixes = isFull ? Enumerable.Range(0, 256).Select(x => x.ToString("x2", CultureInfo.InvariantCulture)) : sha256s.Select(x => x[..2]).Distinct(StringComparer.Ordinal);
            foreach (string prefix in prefixes)
            {
                string directory_Prefix = Path.Combine(directory, prefix);
                List<string> sha256s_File = isFull && Directory.Exists(directory_Prefix)
                    ? [.. Directory.EnumerateFiles(directory_Prefix, "*.gz").Select(x => Path.GetFileNameWithoutExtension(x)).Where(x => DiGi.Node.Query.IsSha256(x))]
                    : [];

                result += await nodePostgreSQLConverter.DeleteNodeArtifactsAsync(prefix, sha256s_File, Delete, cancellationToken: cancellationToken) ?? 0;
            }

            return result;

            bool Delete(string sha256)
            {
                string? path = Query.ArtifactPath(directory, sha256);
                try
                {
                    // Deleting a file that is not there is no error.
                    if (path is not null && Directory.Exists(Path.GetDirectoryName(path)))
                    {
                        File.Delete(path);
                    }

                    return true;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Serilog.Modify.Log(exception, "{Method}: the file of artifact {Sha256} could not be deleted", nameof(SweepNodeArtifactsAsync), sha256);
                    return false;
                }
            }
        }
    }
}
