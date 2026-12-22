namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a version is higher than the installed one. An equal or lower version is never an update, whoever offers it.
        /// </summary>
        /// <param name="version">The offered version. One that cannot be read is not newer.</param>
        /// <param name="version_Installed">The installed version. Nothing is newer than one that is missing or cannot be read.</param>
        /// <returns>True when the offered version is higher; otherwise, false.</returns>
        public static bool IsVersionNewer(string? version, string? version_Installed)
        {
            return version_Installed is not null && IsVersionSupported(version, version_Installed) && !IsVersionSupported(version_Installed, version);
        }
    }
}
