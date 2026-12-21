using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The body of an operator action.
    /// </summary>
    public class NodeReasonRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly string? reason;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReasonRequest"/> class.
        /// </summary>
        /// <param name="reason">Why the operator acts, or null when it is unknown.</param>
        public NodeReasonRequest(string? reason)
            : base()
        {
            this.reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReasonRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeReasonRequest">The instance to copy, or null for an empty instance.</param>
        public NodeReasonRequest(NodeReasonRequest? nodeReasonRequest)
            : base(nodeReasonRequest)
        {
            if (nodeReasonRequest is not null)
            {
                reason = nodeReasonRequest.reason;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReasonRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeReasonRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets why the operator acts, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Reason => reason;
    }
}