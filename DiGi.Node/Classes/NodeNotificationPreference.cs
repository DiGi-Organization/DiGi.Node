using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Where the events of one category also go.
    /// </summary>
    public class NodeNotificationPreference : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Category))]
        private readonly NodeEventCategory category;

        [JsonInclude, JsonPropertyName(nameof(Channels))]
        private readonly List<NodeNotificationChannel>? channels;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeNotificationPreference"/> class.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <param name="channels">The channels besides the feed.</param>
        public NodeNotificationPreference(NodeEventCategory category, IEnumerable<NodeNotificationChannel>? channels)
            : base()
        {
            this.category = category;
            this.channels = channels is null ? null : [.. channels];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeNotificationPreference"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeNotificationPreference">The instance to copy, or null for an empty instance.</param>
        public NodeNotificationPreference(NodeNotificationPreference? nodeNotificationPreference)
            : base(nodeNotificationPreference)
        {
            if (nodeNotificationPreference is not null)
            {
                category = nodeNotificationPreference.category;
                channels = nodeNotificationPreference.channels is null ? null : [.. nodeNotificationPreference.channels];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeNotificationPreference"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeNotificationPreference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the category.
        /// </summary>
        [JsonIgnore]
        public NodeEventCategory Category => category;

        /// <summary>
        /// Gets the channels besides the feed.
        /// </summary>
        [JsonIgnore]
        public List<NodeNotificationChannel>? Channels => channels is null ? null : [.. channels];
    }
}