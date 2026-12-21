using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A page of events.
    /// </summary>
    public class NodeEventsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeEvents))]
        private readonly List<NodeEvent>? nodeEvents;

        [JsonInclude, JsonPropertyName(nameof(Cursor))]
        private readonly string? cursor;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventsResult"/> class.
        /// </summary>
        /// <param name="nodeEvents">The events.</param>
        /// <param name="cursor">The value to ask for the events after these.</param>
        public NodeEventsResult(IEnumerable<NodeEvent>? nodeEvents, string? cursor)
            : base()
        {
            this.nodeEvents = Core.Query.CloneAndFilterNulls(nodeEvents);
            this.cursor = cursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeEventsResult">The instance to copy, or null for an empty instance.</param>
        public NodeEventsResult(NodeEventsResult? nodeEventsResult)
            : base(nodeEventsResult)
        {
            if (nodeEventsResult is not null)
            {
                nodeEvents = Core.Query.CloneAndFilterNulls(nodeEventsResult.nodeEvents);
                cursor = nodeEventsResult.cursor;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeEventsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the events.
        /// </summary>
        [JsonIgnore]
        public List<NodeEvent>? NodeEvents => Core.Query.CloneAndFilterNulls(nodeEvents);

        /// <summary>
        /// Gets the value to ask for the events after these.
        /// </summary>
        [JsonIgnore]
        public string? Cursor => cursor;
    }
}