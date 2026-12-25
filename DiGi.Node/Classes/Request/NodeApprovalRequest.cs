using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The user's Run for a request of an AI model that waits.
    /// </summary>
    public class NodeApprovalRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(Always))]
        private readonly bool always;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeApprovalRequest"/> class.
        /// </summary>
        /// <param name="nodeId">Another machine to run it on, or null to keep the request's.</param>
        /// <param name="always">Whether to allow the same from now on.</param>
        public NodeApprovalRequest(Guid? nodeId, bool always)
            : base()
        {
            this.nodeId = nodeId;
            this.always = always;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeApprovalRequest"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeApprovalRequest">The instance to copy.</param>
        public NodeApprovalRequest(NodeApprovalRequest? nodeApprovalRequest)
            : base(nodeApprovalRequest)
        {
            if (nodeApprovalRequest is not null)
            {
                nodeId = nodeApprovalRequest.nodeId;
                always = nodeApprovalRequest.always;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeApprovalRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeApprovalRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets another machine to run it on, or null to keep the request's.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets whether to allow the same from now on.
        /// </summary>
        [JsonIgnore]
        public bool Always => always;
    }
}
