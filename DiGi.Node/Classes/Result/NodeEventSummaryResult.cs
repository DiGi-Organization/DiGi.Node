using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What the bell of the web page shows.
    /// </summary>
    public class NodeEventSummaryResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Unread))]
        private readonly int unread;

        [JsonInclude, JsonPropertyName(nameof(Pinned))]
        private readonly bool pinned;

        [JsonInclude, JsonPropertyName(nameof(Poll))]
        private readonly bool poll;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventSummaryResult"/> class.
        /// </summary>
        /// <param name="unread">The number of unread warnings, decisions and security events.</param>
        /// <param name="pinned">The answer whether a decision or security event is among them.</param>
        /// <param name="poll">The answer whether the page should keep asking.</param>
        public NodeEventSummaryResult(int unread, bool pinned, bool poll)
            : base()
        {
            this.unread = unread;
            this.pinned = pinned;
            this.poll = poll;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventSummaryResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeEventSummaryResult">The instance to copy, or null for an empty instance.</param>
        public NodeEventSummaryResult(NodeEventSummaryResult? nodeEventSummaryResult)
            : base(nodeEventSummaryResult)
        {
            if (nodeEventSummaryResult is not null)
            {
                unread = nodeEventSummaryResult.unread;
                pinned = nodeEventSummaryResult.pinned;
                poll = nodeEventSummaryResult.poll;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventSummaryResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeEventSummaryResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of unread warnings, decisions and security events.
        /// </summary>
        [JsonIgnore]
        public int Unread => unread;

        /// <summary>
        /// Gets the answer whether a decision or security event is among them.
        /// </summary>
        [JsonIgnore]
        public bool Pinned => pinned;

        /// <summary>
        /// Gets the answer whether the page should keep asking.
        /// </summary>
        [JsonIgnore]
        public bool Poll => poll;
    }
}