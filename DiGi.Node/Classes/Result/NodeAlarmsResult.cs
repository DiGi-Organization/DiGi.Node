using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The open alarms and the recent ones.
    /// </summary>
    public class NodeAlarmsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeAlarms))]
        private readonly List<NodeAlarm>? nodeAlarms;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarmsResult"/> class.
        /// </summary>
        /// <param name="nodeAlarms">The alarms.</param>
        public NodeAlarmsResult(IEnumerable<NodeAlarm>? nodeAlarms)
            : base()
        {
            this.nodeAlarms = Core.Query.CloneAndFilterNulls(nodeAlarms);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarmsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAlarmsResult">The instance to copy, or null for an empty instance.</param>
        public NodeAlarmsResult(NodeAlarmsResult? nodeAlarmsResult)
            : base(nodeAlarmsResult)
        {
            if (nodeAlarmsResult is not null)
            {
                nodeAlarms = Core.Query.CloneAndFilterNulls(nodeAlarmsResult.nodeAlarms);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarmsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAlarmsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the alarms.
        /// </summary>
        [JsonIgnore]
        public List<NodeAlarm>? NodeAlarms => Core.Query.CloneAndFilterNulls(nodeAlarms);
    }
}