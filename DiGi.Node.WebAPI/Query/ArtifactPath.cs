using System.IO;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the path of the file of an artifact: its id, in a folder of the first two digits (18 §4.2).
        /// </summary>
        /// <param name="directory">The folder of the artifacts.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <returns>The path, or null without a folder or for a text that is no id. No other text of a request ever reaches a path.</returns>
        public static string? ArtifactPath(string? directory, string? sha256)
        {
            return string.IsNullOrWhiteSpace(directory) || !DiGi.Node.Query.IsSha256(sha256) ? null : Path.Combine(directory, sha256![..2], sha256 + ".gz");
        }
    }
}
