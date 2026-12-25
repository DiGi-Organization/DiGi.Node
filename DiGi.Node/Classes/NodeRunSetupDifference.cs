using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One thing that differs from the last time a saved setup ran, with the sentence the page shows (25 §6).
    /// </summary>
    public class NodeRunSetupDifference : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Change))]
        private readonly NodeRunSetupChange change;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupDifference"/> class.
        /// </summary>
        /// <param name="change">What differs.</param>
        /// <param name="message">The sentence for the user.</param>
        public NodeRunSetupDifference(NodeRunSetupChange change, string? message)
            : base()
        {
            this.change = change;
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupDifference"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunSetupDifference">The instance to copy, or null for an empty instance.</param>
        public NodeRunSetupDifference(NodeRunSetupDifference? nodeRunSetupDifference)
            : base(nodeRunSetupDifference)
        {
            if (nodeRunSetupDifference is not null)
            {
                change = nodeRunSetupDifference.change;
                message = nodeRunSetupDifference.message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupDifference"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunSetupDifference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets what differs.
        /// </summary>
        [JsonIgnore]
        public NodeRunSetupChange Change => change;

        /// <summary>
        /// Gets the sentence for the user.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;
    }
}
