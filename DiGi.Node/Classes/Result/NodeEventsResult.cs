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

        [JsonInclude, JsonPropertyName(nameof(OlderCursor))]
        private readonly string? olderCursor;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventsResult"/> class.
        /// </summary>
        /// <param name="nodeEvents">The events.</param>
        /// <param name="cursor">The value to ask for the events after these.</param>
        /// <param name="olderCursor">The value to ask for the events before these, or null when there are none or the route does not page back.</param>
        public NodeEventsResult(IEnumerable<NodeEvent>? nodeEvents, string? cursor, string? olderCursor = null)
            : base()
        {
            this.nodeEvents = Core.Query.CloneAndFilterNulls(nodeEvents);
            this.cursor = cursor;
            this.olderCursor = olderCursor;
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
                olderCursor = nodeEventsResult.olderCursor;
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

        /// <summary>
        /// Gets the value to ask for the events before these, as <c>before</c> of <c>GET node/user/events</c>, or null when there are none. The events of a machine (<c>GET node/events</c>) are not paged back and carry none.
        /// </summary>
        [JsonIgnore]
        public string? OlderCursor => olderCursor;
    }
}