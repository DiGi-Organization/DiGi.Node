using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// How many elements of a mapped step may fail before the workflow fails (D101). One of the two limits is set, not both.
    /// </summary>
    public class NodeWorkflowFailurePolicy : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(StepId))]
        private readonly string? stepId;

        [JsonInclude, JsonPropertyName(nameof(MaxFailed))]
        private readonly int? maxFailed;

        [JsonInclude, JsonPropertyName(nameof(MaxFailedPercent))]
        private readonly int? maxFailedPercent;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFailurePolicy"/> class.
        /// </summary>
        /// <param name="stepId">The id of the mapped step.</param>
        /// <param name="maxFailed">The number of elements that may fail, or null.</param>
        /// <param name="maxFailedPercent">The share of the elements that may fail in percent, rounded down but at least one element, or null.</param>
        public NodeWorkflowFailurePolicy(string? stepId, int? maxFailed, int? maxFailedPercent)
            : base()
        {
            this.stepId = stepId;
            this.maxFailed = maxFailed;
            this.maxFailedPercent = maxFailedPercent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFailurePolicy"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowFailurePolicy">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowFailurePolicy(NodeWorkflowFailurePolicy? nodeWorkflowFailurePolicy)
            : base(nodeWorkflowFailurePolicy)
        {
            if (nodeWorkflowFailurePolicy is not null)
            {
                stepId = nodeWorkflowFailurePolicy.stepId;
                maxFailed = nodeWorkflowFailurePolicy.maxFailed;
                maxFailedPercent = nodeWorkflowFailurePolicy.maxFailedPercent;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFailurePolicy"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowFailurePolicy(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the mapped step.
        /// </summary>
        [JsonIgnore]
        public string? StepId => stepId;

        /// <summary>
        /// Gets the number of elements that may fail, or null.
        /// </summary>
        [JsonIgnore]
        public int? MaxFailed => maxFailed;

        /// <summary>
        /// Gets the share of the elements that may fail in percent, rounded down but at least one element, or null.
        /// </summary>
        [JsonIgnore]
        public int? MaxFailedPercent => maxFailedPercent;
    }
}
