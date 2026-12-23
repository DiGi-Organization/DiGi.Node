namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// One element of a collection as an artifact of its own, made when a step runs over the collection (18 §5.2).
    /// </summary>
    public class NodeWorkflowElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowElement"/> class.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="typeName">The type of the element, without the name of its assembly.</param>
        /// <param name="storedSha256">The SHA-256 of the compressed file.</param>
        /// <param name="storedBytes">The size of the compressed file.</param>
        /// <param name="contentBytes">The size of the content.</param>
        /// <param name="path">The place of the file until the step expands.</param>
        public NodeWorkflowElement(string sha256, string typeName, string storedSha256, long storedBytes, long contentBytes, string path)
        {
            Sha256 = sha256;
            TypeName = typeName;
            StoredSha256 = storedSha256;
            StoredBytes = storedBytes;
            ContentBytes = contentBytes;
            Path = path;
        }

        /// <summary>
        /// Gets the id of the artifact.
        /// </summary>
        public string Sha256 { get; }

        /// <summary>
        /// Gets the type of the element, without the name of its assembly.
        /// </summary>
        public string TypeName { get; }

        /// <summary>
        /// Gets the SHA-256 of the compressed file.
        /// </summary>
        public string StoredSha256 { get; }

        /// <summary>
        /// Gets the size of the compressed file.
        /// </summary>
        public long StoredBytes { get; }

        /// <summary>
        /// Gets the size of the content.
        /// </summary>
        public long ContentBytes { get; }

        /// <summary>
        /// Gets the place of the file until the step expands.
        /// </summary>
        public string Path { get; }
    }
}
