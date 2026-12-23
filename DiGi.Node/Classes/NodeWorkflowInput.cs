using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Where one input of a step comes from.
    /// </summary>
    public class NodeWorkflowInput : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Binding))]
        private readonly string? binding;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowInput"/> class.
        /// </summary>
        /// <param name="name">The name of the input in the manifest of the package.</param>
        /// <param name="binding">The binding: $params.name, $item, step.output or step.output[*].</param>
        public NodeWorkflowInput(string? name, string? binding)
            : base()
        {
            this.name = name;
            this.binding = binding;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowInput"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowInput">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowInput(NodeWorkflowInput? nodeWorkflowInput)
            : base(nodeWorkflowInput)
        {
            if (nodeWorkflowInput is not null)
            {
                name = nodeWorkflowInput.name;
                binding = nodeWorkflowInput.binding;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowInput"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowInput(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the input in the manifest of the package.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the binding: $params.name, $item, step.output or step.output[*].
        /// </summary>
        [JsonIgnore]
        public string? Binding => binding;
    }
}
