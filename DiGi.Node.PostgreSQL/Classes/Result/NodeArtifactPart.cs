namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// One received part of an upload.
    /// </summary>
    public class NodeArtifactPart
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactPart"/> class.
        /// </summary>
        /// <param name="number">The number of the part; the parts are joined in the order of their numbers.</param>
        /// <param name="storedBytes">Its size as sent, compressed.</param>
        /// <param name="contentBytes">Its uncompressed size.</param>
        /// <param name="sha256">The SHA-256 of the part as sent.</param>
        public NodeArtifactPart(int number, long storedBytes, long contentBytes, string? sha256)
        {
            Number = number;
            StoredBytes = storedBytes;
            ContentBytes = contentBytes;
            Sha256 = sha256;
        }

        /// <summary>
        /// Gets the number of the part; the parts are joined in the order of their numbers.
        /// </summary>
        public int Number { get; }

        /// <summary>
        /// Gets its size as sent, compressed.
        /// </summary>
        public long StoredBytes { get; }

        /// <summary>
        /// Gets its uncompressed size.
        /// </summary>
        public long ContentBytes { get; }

        /// <summary>
        /// Gets the SHA-256 of the part as sent.
        /// </summary>
        public string? Sha256 { get; }
    }
}
