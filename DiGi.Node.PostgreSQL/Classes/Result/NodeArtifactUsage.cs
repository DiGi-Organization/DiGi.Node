namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What an account has stored (18 §4.3).
    /// </summary>
    public class NodeArtifactUsage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUsage"/> class.
        /// </summary>
        /// <param name="referenceBytes">The artifacts it can use, each counted once.</param>
        /// <param name="uploadBytes">The received parts of its unfinished uploads.</param>
        /// <param name="reservedBytes">What its running workflows may still store.</param>
        /// <param name="uploadCount">The number of its unfinished uploads.</param>
        public NodeArtifactUsage(long referenceBytes, long uploadBytes, long reservedBytes, int uploadCount)
        {
            ReferenceBytes = referenceBytes;
            UploadBytes = uploadBytes;
            ReservedBytes = reservedBytes;
            UploadCount = uploadCount;
        }

        /// <summary>
        /// Gets the artifacts it can use, each counted once.
        /// </summary>
        public long ReferenceBytes { get; }

        /// <summary>
        /// Gets the received parts of its unfinished uploads.
        /// </summary>
        public long UploadBytes { get; }

        /// <summary>
        /// Gets what its running workflows may still store.
        /// </summary>
        public long ReservedBytes { get; }

        /// <summary>
        /// Gets the number of its unfinished uploads.
        /// </summary>
        public int UploadCount { get; }
    }
}
