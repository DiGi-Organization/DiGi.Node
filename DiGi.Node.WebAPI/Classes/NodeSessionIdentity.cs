using System;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The machine a request authenticated as, and which of its keys proved it: the current key, or the pending one while a rotation waits for its confirmation (D2).
    /// </summary>
    public class NodeSessionIdentity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionIdentity"/> class.
        /// </summary>
        /// <param name="node">The machine the session belongs to.</param>
        /// <param name="keyPublicHash">The hash of the public key that signed the session (<see cref="DiGi.Node.Query.KeyPublicHash"/>).</param>
        /// <param name="isPendingKey">True when the pending key of a rotation signed the session, which opens only <c>node/key/rotate/confirm</c> (D2).</param>
        public NodeSessionIdentity(DiGi.Node.Classes.Node node, string? keyPublicHash, bool isPendingKey)
        {
            Node = node;
            KeyPublicHash = keyPublicHash;
            IsPendingKey = isPendingKey;
        }

        /// <summary>
        /// Gets the machine the session belongs to.
        /// </summary>
        public DiGi.Node.Classes.Node Node { get; }

        /// <summary>
        /// Gets the hash of the public key that signed the session.
        /// </summary>
        public string? KeyPublicHash { get; }

        /// <summary>
        /// Gets the answer whether the pending key of a rotation signed the session.
        /// </summary>
        public bool IsPendingKey { get; }
    }
}
