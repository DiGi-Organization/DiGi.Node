using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The saved setups of the caller.
    /// </summary>
    public class NodeRunSetupsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeRunSetups))]
        private readonly List<NodeRunSetupResult>? nodeRunSetups;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupsResult"/> class.
        /// </summary>
        /// <param name="nodeRunSetups">The setups, ordered by name.</param>
        public NodeRunSetupsResult(IEnumerable<NodeRunSetupResult>? nodeRunSetups)
            : base()
        {
            this.nodeRunSetups = Core.Query.CloneAndFilterNulls(nodeRunSetups);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunSetupsResult">The instance to copy, or null for an empty instance.</param>
        public NodeRunSetupsResult(NodeRunSetupsResult? nodeRunSetupsResult)
            : base(nodeRunSetupsResult)
        {
            if (nodeRunSetupsResult is not null)
            {
                nodeRunSetups = Core.Query.CloneAndFilterNulls(nodeRunSetupsResult.nodeRunSetups);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunSetupsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the setups, ordered by name.
        /// </summary>
        [JsonIgnore]
        public List<NodeRunSetupResult>? NodeRunSetups => Core.Query.CloneAndFilterNulls(nodeRunSetups);
    }
}
