using System.IO;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the full path of the folder of the artifacts. A relative folder is resolved against the folder of the extension.
        /// </summary>
        /// <param name="directory">The folder of the extension, or null for the current folder.</param>
        /// <param name="artifactsDirectory">The folder of the artifacts, from <c>Node.json</c>.</param>
        /// <returns>The full path, or null when no folder is configured.</returns>
        public static string? ArtifactsDirectory(string? directory, string? artifactsDirectory)
        {
            if (string.IsNullOrWhiteSpace(artifactsDirectory))
            {
                return null;
            }

            return Path.GetFullPath(artifactsDirectory, string.IsNullOrWhiteSpace(directory) ? Directory.GetCurrentDirectory() : Path.GetFullPath(directory));
        }
    }
}
