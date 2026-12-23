using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One step of a workflow.
    /// </summary>
    public class NodeWorkflowStep : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly string? id;

        [JsonInclude, JsonPropertyName(nameof(PackageName))]
        private readonly string? packageName;

        [JsonInclude, JsonPropertyName(nameof(PackageVersion))]
        private readonly string? packageVersion;

        [JsonInclude, JsonPropertyName(nameof(Inputs))]
        private readonly List<NodeWorkflowInput>? inputs;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Map))]
        private readonly NodeWorkflowMap? map;

        [JsonInclude, JsonPropertyName(nameof(AllowEmpty))]
        private readonly bool allowEmpty;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStep"/> class.
        /// </summary>
        /// <param name="id">The id of the step, unique in the workflow.</param>
        /// <param name="packageName">The name of the package, or of a server step.</param>
        /// <param name="packageVersion">The version of the package.</param>
        /// <param name="nodeWorkflowInputs">Where each input comes from.</param>
        /// <param name="parametersJson">The parameters of the step as a JSON object in text form. A string of the form $params.name takes the value of that parameter of the workflow.</param>
        /// <param name="nodeWorkflowMap">The collection the step runs over, or null for a step that runs once.</param>
        /// <param name="allowEmpty">The answer whether the step may run over an empty collection. Otherwise an empty one fails the workflow.</param>
        public NodeWorkflowStep(string? id, string? packageName, string? packageVersion, IEnumerable<NodeWorkflowInput>? nodeWorkflowInputs, string? parametersJson, NodeWorkflowMap? nodeWorkflowMap, bool allowEmpty)
            : base()
        {
            this.id = id;
            this.packageName = packageName;
            this.packageVersion = packageVersion;
            inputs = Core.Query.CloneAndFilterNulls(nodeWorkflowInputs);
            this.parametersJson = parametersJson;
            map = Core.Query.Clone(nodeWorkflowMap);
            this.allowEmpty = allowEmpty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStep"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowStep">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowStep(NodeWorkflowStep? nodeWorkflowStep)
            : base(nodeWorkflowStep)
        {
            if (nodeWorkflowStep is not null)
            {
                id = nodeWorkflowStep.id;
                packageName = nodeWorkflowStep.packageName;
                packageVersion = nodeWorkflowStep.packageVersion;
                inputs = Core.Query.CloneAndFilterNulls(nodeWorkflowStep.inputs);
                parametersJson = nodeWorkflowStep.parametersJson;
                map = Core.Query.Clone(nodeWorkflowStep.map);
                allowEmpty = nodeWorkflowStep.allowEmpty;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStep"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowStep(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the step, unique in the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Id => id;

        /// <summary>
        /// Gets the name of the package, or of a server step.
        /// </summary>
        [JsonIgnore]
        public string? PackageName => packageName;

        /// <summary>
        /// Gets the version of the package.
        /// </summary>
        [JsonIgnore]
        public string? PackageVersion => packageVersion;

        /// <summary>
        /// Gets where each input comes from.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowInput>? Inputs => Core.Query.CloneAndFilterNulls(inputs);

        /// <summary>
        /// Gets the parameters of the step as a JSON object in text form. A string of the form $params.name takes the value of that parameter of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets the collection the step runs over, or null for a step that runs once.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowMap? Map => Core.Query.Clone(map);

        /// <summary>
        /// Gets the answer whether the step may run over an empty collection. Otherwise an empty one fails the workflow.
        /// </summary>
        [JsonIgnore]
        public bool AllowEmpty => allowEmpty;
    }
}
