using DiGi.Node.Enums;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The key material of a machine: the key that signs its requests now, and the one that waits for its confirmation.
    /// <para>The contract <see cref="DiGi.Node.Classes.Node"/> deliberately carries no part of it.</para>
    /// </summary>
    public class NodeKeyResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeKeyResult"/> class.
        /// </summary>
        /// <param name="publicKey">The public part of the current key, SPKI Base64.</param>
        /// <param name="keyKind">Where the current key is kept.</param>
        /// <param name="keyCreatedAt">When the current key took over, or null when it is unknown.</param>
        /// <param name="pendingPublicKey">The public part of the key that waits for its confirmation, or null when there is none.</param>
        /// <param name="pendingKeyKind">Where the waiting key is kept; <see cref="NodeKeyKind.Undefined"/> when there is none.</param>
        /// <param name="pendingSince">When the waiting key was set, or null when there is none.</param>
        public NodeKeyResult(string? publicKey, NodeKeyKind keyKind, DateTimeOffset? keyCreatedAt, string? pendingPublicKey, NodeKeyKind pendingKeyKind, DateTimeOffset? pendingSince)
        {
            PublicKey = publicKey;
            KeyKind = keyKind;
            KeyCreatedAt = keyCreatedAt;
            PendingPublicKey = pendingPublicKey;
            PendingKeyKind = pendingKeyKind;
            PendingSince = pendingSince;
        }

        /// <summary>
        /// Gets the public part of the current key, SPKI Base64.
        /// </summary>
        public string? PublicKey { get; }

        /// <summary>
        /// Gets where the current key is kept.
        /// </summary>
        public NodeKeyKind KeyKind { get; }

        /// <summary>
        /// Gets when the current key took over, or null when it is unknown.
        /// </summary>
        public DateTimeOffset? KeyCreatedAt { get; }

        /// <summary>
        /// Gets the public part of the key that waits for its confirmation, or null when there is none.
        /// </summary>
        public string? PendingPublicKey { get; }

        /// <summary>
        /// Gets where the waiting key is kept; <see cref="NodeKeyKind.Undefined"/> when there is none.
        /// </summary>
        public NodeKeyKind PendingKeyKind { get; }

        /// <summary>
        /// Gets when the waiting key was set, or null when there is none.
        /// </summary>
        public DateTimeOffset? PendingSince { get; }
    }
}
