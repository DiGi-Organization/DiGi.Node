using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Registers a new key of a machine as pending.
    /// </summary>
    public class NodeKeyRotateRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NewPublicKey))]
        private readonly string? newPublicKey;

        [JsonInclude, JsonPropertyName(nameof(NewKeyKind))]
        private readonly NodeKeyKind newKeyKind;

        [JsonInclude, JsonPropertyName(nameof(Challenge))]
        private readonly string? challenge;

        [JsonInclude, JsonPropertyName(nameof(OldKeySignature))]
        private readonly string? oldKeySignature;

        [JsonInclude, JsonPropertyName(nameof(NewKeySignature))]
        private readonly string? newKeySignature;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeKeyRotateRequest"/> class.
        /// </summary>
        /// <param name="newPublicKey">The new public key, Base64 SubjectPublicKeyInfo.</param>
        /// <param name="newKeyKind">The place the new key is kept, as reported.</param>
        /// <param name="challenge">The challenge of the server.</param>
        /// <param name="oldKeySignature">The signature of the rotation text by the old key, Base64.</param>
        /// <param name="newKeySignature">The signature of the rotation text by the new key, Base64.</param>
        public NodeKeyRotateRequest(string? newPublicKey, NodeKeyKind newKeyKind, string? challenge, string? oldKeySignature, string? newKeySignature)
            : base()
        {
            this.newPublicKey = newPublicKey;
            this.newKeyKind = newKeyKind;
            this.challenge = challenge;
            this.oldKeySignature = oldKeySignature;
            this.newKeySignature = newKeySignature;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeKeyRotateRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeKeyRotateRequest">The instance to copy, or null for an empty instance.</param>
        public NodeKeyRotateRequest(NodeKeyRotateRequest? nodeKeyRotateRequest)
            : base(nodeKeyRotateRequest)
        {
            if (nodeKeyRotateRequest is not null)
            {
                newPublicKey = nodeKeyRotateRequest.newPublicKey;
                newKeyKind = nodeKeyRotateRequest.newKeyKind;
                challenge = nodeKeyRotateRequest.challenge;
                oldKeySignature = nodeKeyRotateRequest.oldKeySignature;
                newKeySignature = nodeKeyRotateRequest.newKeySignature;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeKeyRotateRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeKeyRotateRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the new public key, Base64 SubjectPublicKeyInfo.
        /// </summary>
        [JsonIgnore]
        public string? NewPublicKey => newPublicKey;

        /// <summary>
        /// Gets the place the new key is kept, as reported.
        /// </summary>
        [JsonIgnore]
        public NodeKeyKind NewKeyKind => newKeyKind;

        /// <summary>
        /// Gets the challenge of the server.
        /// </summary>
        [JsonIgnore]
        public string? Challenge => challenge;

        /// <summary>
        /// Gets the signature of the rotation text by the old key, Base64.
        /// </summary>
        [JsonIgnore]
        public string? OldKeySignature => oldKeySignature;

        /// <summary>
        /// Gets the signature of the rotation text by the new key, Base64.
        /// </summary>
        [JsonIgnore]
        public string? NewKeySignature => newKeySignature;
    }
}