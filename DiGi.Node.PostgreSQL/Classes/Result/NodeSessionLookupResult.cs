namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to a lookup of a session token: the machine of the live session and the hash of the public key that signed it.
    /// </summary>
    public class NodeSessionLookupResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionLookupResult"/> class.
        /// </summary>
        /// <param name="node">The machine the session belongs to.</param>
        /// <param name="keyPublicHash">The hash of the public key that signed the session, or null.</param>
        public NodeSessionLookupResult(DiGi.Node.Classes.Node node, string? keyPublicHash)
        {
            Node = node;
            KeyPublicHash = keyPublicHash;
        }

        /// <summary>
        /// Gets the machine the session belongs to.
        /// </summary>
        public DiGi.Node.Classes.Node Node { get; }

        /// <summary>
        /// Gets the identity of the public key that signed the session: the SHA-256 (hexadecimal) of the key text, as <c>DiGi.Node.Query.KeyPublicHash</c> computes it, or null.
        /// </summary>
        public string? KeyPublicHash { get; }
    }
}
