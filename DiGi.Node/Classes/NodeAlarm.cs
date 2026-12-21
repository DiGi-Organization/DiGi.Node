using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// An alarm of the service, told to the operator.
    /// </summary>
    public class NodeAlarm : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(Severity))]
        private readonly NodeEventSeverity severity;

        [JsonInclude, JsonPropertyName(nameof(RaisedAt))]
        private readonly DateTimeOffset? raisedAt;

        [JsonInclude, JsonPropertyName(nameof(OverAt))]
        private readonly DateTimeOffset? overAt;

        [JsonInclude, JsonPropertyName(nameof(DataJson))]
        private readonly string? dataJson;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarm"/> class.
        /// </summary>
        /// <param name="key">What the alarm is about, or null when it is unknown.</param>
        /// <param name="severity">How important the alarm is.</param>
        /// <param name="raisedAt">The time the alarm was raised, or null when it is unknown.</param>
        /// <param name="overAt">The time the alarm was over, or null while it is open.</param>
        /// <param name="dataJson">The values of the alarm as JSON, or null when they are unknown.</param>
        public NodeAlarm(string? key, NodeEventSeverity severity, DateTimeOffset? raisedAt, DateTimeOffset? overAt, string? dataJson)
            : base()
        {
            this.key = key;
            this.severity = severity;
            this.raisedAt = raisedAt;
            this.overAt = overAt;
            this.dataJson = dataJson;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarm"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAlarm">The instance to copy, or null for an empty instance.</param>
        public NodeAlarm(NodeAlarm? nodeAlarm)
            : base(nodeAlarm)
        {
            if (nodeAlarm is not null)
            {
                key = nodeAlarm.key;
                severity = nodeAlarm.severity;
                raisedAt = nodeAlarm.raisedAt;
                overAt = nodeAlarm.overAt;
                dataJson = nodeAlarm.dataJson;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarm"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAlarm(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets what the alarm is about, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets how important the alarm is.
        /// </summary>
        [JsonIgnore]
        public NodeEventSeverity Severity => severity;

        /// <summary>
        /// Gets the time the alarm was raised, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? RaisedAt => raisedAt;

        /// <summary>
        /// Gets the time the alarm was over, or null while it is open.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? OverAt => overAt;

        /// <summary>
        /// Gets the values of the alarm as JSON, or null when they are unknown.
        /// </summary>
        [JsonIgnore]
        public string? DataJson => dataJson;
    }
}