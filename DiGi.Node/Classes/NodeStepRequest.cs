using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The input of a job that runs a step: its parameters and, for each input, the ids of its artifacts. The server makes it; the machine downloads the artifacts with the token of the job.
    /// </summary>
    public class NodeStepRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Inputs))]
        private readonly List<NodeStepRequestInput>? inputs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepRequest"/> class.
        /// </summary>
        /// <param name="parametersJson">The parameters of the step as JSON text, checked against the schema of its manifest.</param>
        /// <param name="nodeStepRequestInputs">The inputs of the step.</param>
        public NodeStepRequest(string? parametersJson, IEnumerable<NodeStepRequestInput>? nodeStepRequestInputs)
            : base()
        {
            this.parametersJson = parametersJson;
            inputs = Core.Query.CloneAndFilterNulls(nodeStepRequestInputs);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeStepRequest">The instance to copy, or null for an empty instance.</param>
        public NodeStepRequest(NodeStepRequest? nodeStepRequest)
            : base(nodeStepRequest)
        {
            if (nodeStepRequest is not null)
            {
                parametersJson = nodeStepRequest.parametersJson;
                inputs = Core.Query.CloneAndFilterNulls(nodeStepRequest.inputs);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeStepRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the parameters of the step as JSON text, checked against the schema of its manifest.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets the inputs of the step.
        /// </summary>
        [JsonIgnore]
        public List<NodeStepRequestInput>? Inputs => Core.Query.CloneAndFilterNulls(inputs);
    }
}
