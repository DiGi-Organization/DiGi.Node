namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A stored artifact as a caller may download it.
    /// </summary>
    public class NodeArtifactFile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactFile"/> class.
        /// </summary>
        /// <param name="sha256">The id of the artifact, which names its file.</param>
        /// <param name="storedSha256">The SHA-256 of the stored file.</param>
        /// <param name="fileName">The name the account gave the file, or null.</param>
        public NodeArtifactFile(string sha256, string storedSha256, string? fileName)
        {
            Sha256 = sha256;
            StoredSha256 = storedSha256;
            FileName = fileName;
        }

        /// <summary>
        /// Gets the id of the artifact, which names its file.
        /// </summary>
        public string Sha256 { get; }

        /// <summary>
        /// Gets the SHA-256 of the stored file.
        /// </summary>
        public string StoredSha256 { get; }

        /// <summary>
        /// Gets the name the account gave the file, or null.
        /// </summary>
        public string? FileName { get; }
    }
}
