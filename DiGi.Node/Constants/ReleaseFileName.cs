namespace DiGi.Node.Constants
{
    /// <summary>
    /// The names of the files of a release, as the release script writes them and <c>node/releases/{fileName}</c> serves them.
    /// </summary>
    public static class ReleaseFileName
    {
        /// <summary>
        /// The signed index of the newest release, a <see cref="Classes.NodeSignedContent"/> with a <see cref="Classes.NodeReleaseIndex"/>. The tray looks for updates in it.
        /// </summary>
        public const string Index = "release-index.json";

        /// <summary>
        /// The installer of the newest release. The name stays the same for every version, because the download page links to it.
        /// </summary>
        public const string Setup = "DiGi.Node-win-Setup.exe";
    }
}
