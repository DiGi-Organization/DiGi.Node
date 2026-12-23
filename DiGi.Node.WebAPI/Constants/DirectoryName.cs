namespace DiGi.Node.WebAPI.Constants
{
    /// <summary>
    /// The names of the folders the service makes.
    /// </summary>
    public static class DirectoryName
    {
        /// <summary>
        /// The folder of the unfinished uploads inside the folder of the artifacts. The folders beside it have two hexadecimal digits, so the names never meet.
        /// </summary>
        public const string Uploads = "uploads";

        /// <summary>
        /// The beginning of the name of a folder, beside those of the uploads, in which a collection is taken apart.
        /// </summary>
        public const string SplitPrefix = "split-";
    }
}
