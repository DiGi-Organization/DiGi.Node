using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One requirement a machine does not meet.
    /// </summary>
    public class NodeFitItem : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Requirement))]
        private readonly string? requirement;

        [JsonInclude, JsonPropertyName(nameof(IsMinimum))]
        private readonly bool isMinimum;

        [JsonInclude, JsonPropertyName(nameof(RequiredValue))]
        private readonly long? requiredValue;

        [JsonInclude, JsonPropertyName(nameof(ActualValue))]
        private readonly long? actualValue;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeFitItem"/> class.
        /// </summary>
        /// <param name="requirement">The name of the requirement, as in <see cref="MachineRequirement"/>.</param>
        /// <param name="isMinimum">The answer whether it is a minimum, not a recommendation.</param>
        /// <param name="requiredValue">The required value, or null when it is not a number.</param>
        /// <param name="actualValue">The value of the machine, or null when it is unknown.</param>
        /// <param name="message">The text for the user.</param>
        public NodeFitItem(string? requirement, bool isMinimum, long? requiredValue, long? actualValue, string? message)
            : base()
        {
            this.requirement = requirement;
            this.isMinimum = isMinimum;
            this.requiredValue = requiredValue;
            this.actualValue = actualValue;
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeFitItem"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeFitItem">The instance to copy, or null for an empty instance.</param>
        public NodeFitItem(NodeFitItem? nodeFitItem)
            : base(nodeFitItem)
        {
            if (nodeFitItem is not null)
            {
                requirement = nodeFitItem.requirement;
                isMinimum = nodeFitItem.isMinimum;
                requiredValue = nodeFitItem.requiredValue;
                actualValue = nodeFitItem.actualValue;
                message = nodeFitItem.message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeFitItem"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeFitItem(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the requirement, as in <see cref="MachineRequirement"/>.
        /// </summary>
        [JsonIgnore]
        public string? Requirement => requirement;

        /// <summary>
        /// Gets the answer whether it is a minimum, not a recommendation.
        /// </summary>
        [JsonIgnore]
        public bool IsMinimum => isMinimum;

        /// <summary>
        /// Gets the required value, or null when it is not a number.
        /// </summary>
        [JsonIgnore]
        public long? RequiredValue => requiredValue;

        /// <summary>
        /// Gets the value of the machine, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public long? ActualValue => actualValue;

        /// <summary>
        /// Gets the text for the user.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;
    }
}
