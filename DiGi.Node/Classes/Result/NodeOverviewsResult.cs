using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The machines of the caller.
    /// </summary>
    public class NodeOverviewsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeOverviews))]
        private readonly List<NodeOverview>? nodeOverviews;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOverviewsResult"/> class.
        /// </summary>
        /// <param name="nodeOverviews">The machines.</param>
        public NodeOverviewsResult(IEnumerable<NodeOverview>? nodeOverviews)
            : base()
        {
            this.nodeOverviews = Core.Query.CloneAndFilterNulls(nodeOverviews);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOverviewsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeOverviewsResult">The instance to copy, or null for an empty instance.</param>
        public NodeOverviewsResult(NodeOverviewsResult? nodeOverviewsResult)
            : base(nodeOverviewsResult)
        {
            if (nodeOverviewsResult is not null)
            {
                nodeOverviews = Core.Query.CloneAndFilterNulls(nodeOverviewsResult.nodeOverviews);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOverviewsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeOverviewsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the machines.
        /// </summary>
        [JsonIgnore]
        public List<NodeOverview>? NodeOverviews => Core.Query.CloneAndFilterNulls(nodeOverviews);
    }
}