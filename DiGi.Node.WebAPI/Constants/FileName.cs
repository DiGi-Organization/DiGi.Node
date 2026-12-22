namespace DiGi.Node.WebAPI.Constants
{
    /// <summary>
    /// The names of the files the DiGi Node web API reads.
    /// </summary>
    public static class FileName
    {
        /// <summary>
        /// The settings of the service, beside the extension.
        /// </summary>
        public const string NodeConfiguration = "Node.json";

        /// <summary>
        /// The key of the operator routes, beside the extension.
        /// </summary>
        public const string NodeAdminConfiguration = "NodeAdmin.json";

        /// <summary>
        /// The description of the current installer, in the folder of the releases.
        /// </summary>
        public const string NodeRelease = "release.json";

        /// <summary>
        /// The signed list of server keys, in the folder of the releases.
        /// </summary>
        public const string KeyList = "keylist.json";
    }
}
