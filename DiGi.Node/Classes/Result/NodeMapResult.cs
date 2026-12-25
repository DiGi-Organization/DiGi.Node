using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The map values of the tiles of a workflow that finished since the last answer (<c>GET node/user/workflows/{id}/map</c>, 25 §5.2).
    /// </summary>
    public class NodeMapResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Values))]
        private readonly List<PackageMapValue>? values;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly string? value;

        [JsonInclude, JsonPropertyName(nameof(Check))]
        private readonly NodeMapCheck check;

        [JsonInclude, JsonPropertyName(nameof(Tiles))]
        private readonly List<NodeMapTile>? tiles;

        [JsonInclude, JsonPropertyName(nameof(After))]
        private readonly long after;

        [JsonInclude, JsonPropertyName(nameof(HasMore))]
        private readonly bool hasMore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapResult"/> class.
        /// </summary>
        /// <param name="packageMapValues">The values the steps of the workflow declare.</param>
        /// <param name="value">The column of the value the rows hold, or null for a workflow without a map.</param>
        /// <param name="nodeMapCheck">What the server has said about the values.</param>
        /// <param name="nodeMapTiles">The tiles that finished since the last answer.</param>
        /// <param name="after">The number to ask with next.</param>
        /// <param name="hasMore">Whether more finished tiles wait than one answer holds.</param>
        public NodeMapResult(IEnumerable<PackageMapValue>? packageMapValues, string? value, NodeMapCheck nodeMapCheck, IEnumerable<NodeMapTile>? nodeMapTiles, long after, bool hasMore)
            : base()
        {
            values = Core.Query.CloneAndFilterNulls(packageMapValues);
            this.value = value;
            check = nodeMapCheck;
            tiles = Core.Query.CloneAndFilterNulls(nodeMapTiles);
            this.after = after;
            this.hasMore = hasMore;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapResult"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeMapResult">The instance to copy.</param>
        public NodeMapResult(NodeMapResult? nodeMapResult)
            : base(nodeMapResult)
        {
            if (nodeMapResult is not null)
            {
                values = Core.Query.CloneAndFilterNulls(nodeMapResult.values);
                value = nodeMapResult.value;
                check = nodeMapResult.check;
                tiles = Core.Query.CloneAndFilterNulls(nodeMapResult.tiles);
                after = nodeMapResult.after;
                hasMore = nodeMapResult.hasMore;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeMapResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the values the steps of the workflow declare, empty for a workflow without a map.
        /// </summary>
        [JsonIgnore]
        public List<PackageMapValue>? Values => Core.Query.CloneAndFilterNulls(values);

        /// <summary>
        /// Gets the column of the value the rows hold.
        /// </summary>
        [JsonIgnore]
        public string? Value => value;

        /// <summary>
        /// Gets what the server has said about the values, those of earlier answers too.
        /// </summary>
        [JsonIgnore]
        public NodeMapCheck Check => check;

        /// <summary>
        /// Gets the tiles that finished since the last answer. A building that is in none of the answers still waits.
        /// </summary>
        [JsonIgnore]
        public List<NodeMapTile>? Tiles => Core.Query.CloneAndFilterNulls(tiles);

        /// <summary>
        /// Gets the number to ask with next.
        /// </summary>
        [JsonIgnore]
        public long After => after;

        /// <summary>
        /// Gets a value indicating whether more finished tiles wait, so the caller asks again at once.
        /// </summary>
        [JsonIgnore]
        public bool HasMore => hasMore;
    }
}
