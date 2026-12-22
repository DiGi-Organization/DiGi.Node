using System.IO;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the full path of the folder of the releases. A relative folder is resolved against the folder of the extension (D10).
        /// </summary>
        /// <param name="directory">The folder of the extension, or null for the current folder.</param>
        /// <param name="releasesDirectory">The folder of the published releases, from <c>Node.json</c>.</param>
        /// <returns>The full path, or null when no folder is configured.</returns>
        public static string? ReleasesDirectory(string? directory, string? releasesDirectory)
        {
            if (string.IsNullOrWhiteSpace(releasesDirectory))
            {
                return null;
            }

            return Path.GetFullPath(releasesDirectory, string.IsNullOrWhiteSpace(directory) ? Directory.GetCurrentDirectory() : Path.GetFullPath(directory));
        }
    }
}
