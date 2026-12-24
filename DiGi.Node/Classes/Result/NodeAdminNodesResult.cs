using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The machines of the service as the operator sees them.
    /// </summary>
    public class NodeAdminNodesResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeAdminNodes))]
        private readonly List<NodeAdminNode>? nodeAdminNodes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNodesResult"/> class.
        /// </summary>
        /// <param name="nodeAdminNodes">The machines.</param>
        public NodeAdminNodesResult(IEnumerable<NodeAdminNode>? nodeAdminNodes)
            : base()
        {
            this.nodeAdminNodes = Core.Query.CloneAndFilterNulls(nodeAdminNodes);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNodesResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminNodesResult">The instance to copy, or null for an empty instance.</param>
        public NodeAdminNodesResult(NodeAdminNodesResult? nodeAdminNodesResult)
            : base(nodeAdminNodesResult)
        {
            if (nodeAdminNodesResult is not null)
            {
                nodeAdminNodes = Core.Query.CloneAndFilterNulls(nodeAdminNodesResult.nodeAdminNodes);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNodesResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminNodesResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the machines.
        /// </summary>
        [JsonIgnore]
        public List<NodeAdminNode>? NodeAdminNodes => nodeAdminNodes;
    }
}
