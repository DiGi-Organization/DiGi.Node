using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Asks for a challenge a machine signs to get a session.
    /// </summary>
    public class NodeSessionChallengeRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid nodeId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeRequest"/> class.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        public NodeSessionChallengeRequest(Guid nodeId)
            : base()
        {
            this.nodeId = nodeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSessionChallengeRequest">The instance to copy, or null for an empty instance.</param>
        public NodeSessionChallengeRequest(NodeSessionChallengeRequest? nodeSessionChallengeRequest)
            : base(nodeSessionChallengeRequest)
        {
            if (nodeSessionChallengeRequest is not null)
            {
                nodeId = nodeSessionChallengeRequest.nodeId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSessionChallengeRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the machine.
        /// </summary>
        [JsonIgnore]
        public Guid NodeId => nodeId;
    }
}