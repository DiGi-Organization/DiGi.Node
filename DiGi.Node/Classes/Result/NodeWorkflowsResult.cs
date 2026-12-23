using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The workflows of the caller.
    /// </summary>
    public class NodeWorkflowsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeWorkflows))]
        private readonly List<NodeWorkflowResult>? nodeWorkflows;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowsResult"/> class.
        /// </summary>
        /// <param name="nodeWorkflows">The workflows, the newest first.</param>
        public NodeWorkflowsResult(IEnumerable<NodeWorkflowResult>? nodeWorkflows)
            : base()
        {
            this.nodeWorkflows = Core.Query.CloneAndFilterNulls(nodeWorkflows);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowsResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowsResult(NodeWorkflowsResult? nodeWorkflowsResult)
            : base(nodeWorkflowsResult)
        {
            if (nodeWorkflowsResult is not null)
            {
                nodeWorkflows = Core.Query.CloneAndFilterNulls(nodeWorkflowsResult.nodeWorkflows);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the workflows, the newest first.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowResult>? NodeWorkflows => Core.Query.CloneAndFilterNulls(nodeWorkflows);
    }
}
