namespace DiGi.Node.Constants
{
    /// <summary>
    /// The names of the capabilities a package may ask for. Which trust level may have which one is decided by <see cref="DiGi.Node.Query.IsCapabilityAllowed"/>.
    /// </summary>
    public static class Capability
    {
        /// <summary>
        /// Reading the GIS data routes as the owner of the job.
        /// </summary>
        public const string GisRead = "gis.read";

        /// <summary>
        /// Direct3D 12 device access, in a plain AppContainer only.
        /// </summary>
        public const string Gpu = "gpu";

        /// <summary>
        /// Reading a file or folder the person at the machine picks for this one job.
        /// </summary>
        public const string FilesReadUserPicked = "files.read.user-picked";

        /// <summary>
        /// Direct internet access. Never allowed.
        /// </summary>
        public const string NetworkAny = "network.any";

        /// <summary>
        /// Starting child processes, which stay in the same sandbox.
        /// </summary>
        public const string ProcessSpawn = "process.spawn";
    }
}
