using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The definition of a workflow: a graph of steps without circles (18 §5.1). It holds no values of a run; those come with the request that starts it.
    /// </summary>
    public class NodeWorkflow : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Steps))]
        private readonly List<NodeWorkflowStep>? steps;

        [JsonInclude, JsonPropertyName(nameof(FailurePolicies))]
        private readonly List<NodeWorkflowFailurePolicy>? failurePolicies;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflow"/> class.
        /// </summary>
        /// <param name="name">The name of the workflow.</param>
        /// <param name="version">The version of the workflow.</param>
        /// <param name="parametersJson">The JSON Schema of the parameters as text. It is text because a JSON object member is lost in a round trip.</param>
        /// <param name="nodeWorkflowSteps">The steps.</param>
        /// <param name="nodeWorkflowFailurePolicies">How many elements of a mapped step may fail. A step without an entry allows none.</param>
        public NodeWorkflow(string? name, string? version, string? parametersJson, IEnumerable<NodeWorkflowStep>? nodeWorkflowSteps, IEnumerable<NodeWorkflowFailurePolicy>? nodeWorkflowFailurePolicies)
            : base()
        {
            this.name = name;
            this.version = version;
            this.parametersJson = parametersJson;
            steps = Core.Query.CloneAndFilterNulls(nodeWorkflowSteps);
            failurePolicies = Core.Query.CloneAndFilterNulls(nodeWorkflowFailurePolicies);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflow"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflow">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflow(NodeWorkflow? nodeWorkflow)
            : base(nodeWorkflow)
        {
            if (nodeWorkflow is not null)
            {
                name = nodeWorkflow.name;
                version = nodeWorkflow.version;
                parametersJson = nodeWorkflow.parametersJson;
                steps = Core.Query.CloneAndFilterNulls(nodeWorkflow.steps);
                failurePolicies = Core.Query.CloneAndFilterNulls(nodeWorkflow.failurePolicies);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflow"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflow(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the JSON Schema of the parameters as text. It is text because a JSON object member is lost in a round trip.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets the steps.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowStep>? Steps => Core.Query.CloneAndFilterNulls(steps);

        /// <summary>
        /// Gets how many elements of a mapped step may fail. A step without an entry allows none.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowFailurePolicy>? FailurePolicies => Core.Query.CloneAndFilterNulls(failurePolicies);
    }
}
