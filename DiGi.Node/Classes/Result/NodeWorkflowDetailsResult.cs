using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One workflow with its steps and its result.
    /// </summary>
    public class NodeWorkflowDetailsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeWorkflow))]
        private readonly NodeWorkflowResult? nodeWorkflow;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Steps))]
        private readonly List<NodeWorkflowStepResult>? steps;

        [JsonInclude, JsonPropertyName(nameof(Outputs))]
        private readonly List<NodeWorkflowOutputResult>? outputs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDetailsResult"/> class.
        /// </summary>
        /// <param name="nodeWorkflowResult">The workflow.</param>
        /// <param name="parametersJson">The values of its parameters.</param>
        /// <param name="nodeWorkflowStepResults">Its steps, in the order of the definition.</param>
        /// <param name="nodeWorkflowOutputResults">The artifacts of its result, at most 2,000, empty before it ends.</param>
        public NodeWorkflowDetailsResult(NodeWorkflowResult? nodeWorkflowResult, string? parametersJson, IEnumerable<NodeWorkflowStepResult>? nodeWorkflowStepResults, IEnumerable<NodeWorkflowOutputResult>? nodeWorkflowOutputResults)
            : base()
        {
            nodeWorkflow = Core.Query.Clone(nodeWorkflowResult);
            this.parametersJson = parametersJson;
            steps = Core.Query.CloneAndFilterNulls(nodeWorkflowStepResults);
            outputs = Core.Query.CloneAndFilterNulls(nodeWorkflowOutputResults);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDetailsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowDetailsResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowDetailsResult(NodeWorkflowDetailsResult? nodeWorkflowDetailsResult)
            : base(nodeWorkflowDetailsResult)
        {
            if (nodeWorkflowDetailsResult is not null)
            {
                nodeWorkflow = Core.Query.Clone(nodeWorkflowDetailsResult.nodeWorkflow);
                parametersJson = nodeWorkflowDetailsResult.parametersJson;
                steps = Core.Query.CloneAndFilterNulls(nodeWorkflowDetailsResult.steps);
                outputs = Core.Query.CloneAndFilterNulls(nodeWorkflowDetailsResult.outputs);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowDetailsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowDetailsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the workflow.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowResult? NodeWorkflow => Core.Query.Clone(nodeWorkflow);

        /// <summary>
        /// Gets the values of its parameters.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets its steps, in the order of the definition.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowStepResult>? Steps => Core.Query.CloneAndFilterNulls(steps);

        /// <summary>
        /// Gets the artifacts of its result, at most 2,000, empty before it ends.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowOutputResult>? Outputs => Core.Query.CloneAndFilterNulls(outputs);
    }
}
