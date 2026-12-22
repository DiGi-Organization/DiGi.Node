using DiGi.Node.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the description of the current installer from the folder of the releases, resolved against the folder of the extension as the release route resolves it (D10).
        /// </summary>
        /// <param name="directory">The folder of the extension, the base of a relative releases folder.</param>
        /// <param name="releasesDirectory">The folder of the published releases, from <c>Node.json</c>, absolute or relative to <paramref name="directory"/>.</param>
        /// <returns>The release, or null when it is not configured or cannot be read.</returns>
        public static NodeRelease? NodeRelease(string? directory, string? releasesDirectory)
        {
            return Create.NodeRelease(ReleasesDirectory(directory, releasesDirectory));
        }
    }
}
