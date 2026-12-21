using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The notification preferences of an account, read and written as a whole.
    /// </summary>
    public class NodeNotificationPreferenceSet : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeNotificationPreferences))]
        private readonly List<NodeNotificationPreference>? nodeNotificationPreferences;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeNotificationPreferenceSet"/> class.
        /// </summary>
        /// <param name="nodeNotificationPreferences">The preferences by category.</param>
        public NodeNotificationPreferenceSet(IEnumerable<NodeNotificationPreference>? nodeNotificationPreferences)
            : base()
        {
            this.nodeNotificationPreferences = Core.Query.CloneAndFilterNulls(nodeNotificationPreferences);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeNotificationPreferenceSet"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeNotificationPreferenceSet">The instance to copy, or null for an empty instance.</param>
        public NodeNotificationPreferenceSet(NodeNotificationPreferenceSet? nodeNotificationPreferenceSet)
            : base(nodeNotificationPreferenceSet)
        {
            if (nodeNotificationPreferenceSet is not null)
            {
                nodeNotificationPreferences = Core.Query.CloneAndFilterNulls(nodeNotificationPreferenceSet.nodeNotificationPreferences);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeNotificationPreferenceSet"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeNotificationPreferenceSet(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the preferences by category.
        /// </summary>
        [JsonIgnore]
        public List<NodeNotificationPreference>? NodeNotificationPreferences => Core.Query.CloneAndFilterNulls(nodeNotificationPreferences);
    }
}