using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The system workflows the caller can start, each with the JSON Schema of its parameters.
    /// </summary>
    public class NodeWorkflowDefinitionsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeWorkflows))]
        private readonly List<NodeWorkflow>? nodeWorkflows;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDefinitionsResult"/> class.
        /// </summary>
        /// <param name="nodeWorkflows">The definitions.</param>
        public NodeWorkflowDefinitionsResult(IEnumerable<NodeWorkflow>? nodeWorkflows)
            : base()
        {
            this.nodeWorkflows = Core.Query.CloneAndFilterNulls(nodeWorkflows);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDefinitionsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowDefinitionsResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowDefinitionsResult(NodeWorkflowDefinitionsResult? nodeWorkflowDefinitionsResult)
            : base(nodeWorkflowDefinitionsResult)
        {
            if (nodeWorkflowDefinitionsResult is not null)
            {
                nodeWorkflows = Core.Query.CloneAndFilterNulls(nodeWorkflowDefinitionsResult.nodeWorkflows);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDefinitionsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowDefinitionsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the definitions.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflow>? NodeWorkflows => Core.Query.CloneAndFilterNulls(nodeWorkflows);
    }
}
