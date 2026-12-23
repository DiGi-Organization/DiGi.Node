using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A binding of a workflow, taken apart (18 §5.1).
    /// </summary>
    public class NodeWorkflowBinding : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeWorkflowBindingKind kind;

        [JsonInclude, JsonPropertyName(nameof(StepId))]
        private readonly string? stepId;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowBinding"/> class.
        /// </summary>
        /// <param name="nodeWorkflowBindingKind">What the binding points to.</param>
        /// <param name="stepId">The id of the step whose output is bound, or null.</param>
        /// <param name="name">The name of the parameter or of the output, or null for the element of a map.</param>
        public NodeWorkflowBinding(NodeWorkflowBindingKind nodeWorkflowBindingKind, string? stepId, string? name)
            : base()
        {
            kind = nodeWorkflowBindingKind;
            this.stepId = stepId;
            this.name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowBinding"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowBinding">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowBinding(NodeWorkflowBinding? nodeWorkflowBinding)
            : base(nodeWorkflowBinding)
        {
            if (nodeWorkflowBinding is not null)
            {
                kind = nodeWorkflowBinding.kind;
                stepId = nodeWorkflowBinding.stepId;
                name = nodeWorkflowBinding.name;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowBinding"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowBinding(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets what the binding points to.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowBindingKind Kind => kind;

        /// <summary>
        /// Gets the id of the step whose output is bound, or null.
        /// </summary>
        [JsonIgnore]
        public string? StepId => stepId;

        /// <summary>
        /// Gets the name of the parameter or of the output, or null for the element of a map.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;
    }
}
