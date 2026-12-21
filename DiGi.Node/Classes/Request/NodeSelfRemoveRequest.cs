using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Removes the machine that sends it, signed by its key.
    /// </summary>
    public class NodeSelfRemoveRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid nodeId;

        [JsonInclude, JsonPropertyName(nameof(Challenge))]
        private readonly string? challenge;

        [JsonInclude, JsonPropertyName(nameof(Signature))]
        private readonly string? signature;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSelfRemoveRequest"/> class.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        /// <param name="challenge">The challenge of the server, or null when it is unknown.</param>
        /// <param name="signature">The signature of the removal text, Base64, or null when it is unknown.</param>
        public NodeSelfRemoveRequest(Guid nodeId, string? challenge, string? signature)
            : base()
        {
            this.nodeId = nodeId;
            this.challenge = challenge;
            this.signature = signature;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSelfRemoveRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSelfRemoveRequest">The instance to copy, or null for an empty instance.</param>
        public NodeSelfRemoveRequest(NodeSelfRemoveRequest? nodeSelfRemoveRequest)
            : base(nodeSelfRemoveRequest)
        {
            if (nodeSelfRemoveRequest is not null)
            {
                nodeId = nodeSelfRemoveRequest.nodeId;
                challenge = nodeSelfRemoveRequest.challenge;
                signature = nodeSelfRemoveRequest.signature;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSelfRemoveRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSelfRemoveRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the machine.
        /// </summary>
        [JsonIgnore]
        public Guid NodeId => nodeId;

        /// <summary>
        /// Gets the challenge of the server, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Challenge => challenge;

        /// <summary>
        /// Gets the signature of the removal text, Base64, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Signature => signature;
    }
}