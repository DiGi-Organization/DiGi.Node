using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Keeps an artifact of the caller until it is released again, or releases it (18 §4.3).
    /// </summary>
    public class NodeArtifactPinRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Pinned))]
        private readonly bool pinned;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactPinRequest"/> class.
        /// </summary>
        /// <param name="pinned">The answer whether the artifact is kept.</param>
        public NodeArtifactPinRequest(bool pinned)
            : base()
        {
            this.pinned = pinned;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactPinRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeArtifactPinRequest">The instance to copy, or null for an empty instance.</param>
        public NodeArtifactPinRequest(NodeArtifactPinRequest? nodeArtifactPinRequest)
            : base(nodeArtifactPinRequest)
        {
            if (nodeArtifactPinRequest is not null)
            {
                pinned = nodeArtifactPinRequest.pinned;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactPinRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeArtifactPinRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether the artifact is kept.
        /// </summary>
        [JsonIgnore]
        public bool Pinned => pinned;
    }
}
