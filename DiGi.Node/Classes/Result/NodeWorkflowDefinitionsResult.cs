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

        [JsonInclude, JsonPropertyName(nameof(TrialWorkflows))]
        private readonly List<string>? trialWorkflows;

        [JsonInclude, JsonPropertyName(nameof(TrialElementCount))]
        private readonly int? trialElementCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDefinitionsResult"/> class.
        /// </summary>
        /// <param name="nodeWorkflows">The definitions.</param>
        /// <param name="trialWorkflows">The definitions that have a trial, each as <c>name@version</c>, or null.</param>
        /// <param name="trialElementCount">How many elements a trial of the caller runs, or null when none has a trial.</param>
        public NodeWorkflowDefinitionsResult(IEnumerable<NodeWorkflow>? nodeWorkflows, IEnumerable<string>? trialWorkflows = null, int? trialElementCount = null)
            : base()
        {
            this.nodeWorkflows = Core.Query.CloneAndFilterNulls(nodeWorkflows);
            this.trialWorkflows = trialWorkflows is null ? null : [.. trialWorkflows];
            this.trialElementCount = trialElementCount;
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
                trialWorkflows = nodeWorkflowDefinitionsResult.trialWorkflows is null ? null : [.. nodeWorkflowDefinitionsResult.trialWorkflows];
                trialElementCount = nodeWorkflowDefinitionsResult.trialElementCount;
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

        /// <summary>
        /// Gets the definitions that have a trial (25 §3.3), each as <c>name@version</c>.
        /// </summary>
        [JsonIgnore]
        public List<string>? TrialWorkflows => trialWorkflows is null ? null : [.. trialWorkflows];

        /// <summary>
        /// Gets how many elements a trial of the caller runs, or null when no definition has a trial.
        /// </summary>
        [JsonIgnore]
        public int? TrialElementCount => trialElementCount;
    }
}
