using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One building on a map, keyed by its county part and its reference, because a reference is unique only inside a county part.
    /// </summary>
    public class NodeMapRow : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(Reference))]
        private readonly string? reference;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly double? value;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapRow"/> class.
        /// </summary>
        /// <param name="countyId">The county part of the building.</param>
        /// <param name="reference">The reference of the building inside it.</param>
        /// <param name="value">The value, or null for a building of a tile that gave none.</param>
        public NodeMapRow(int countyId, string? reference, double? value)
            : base()
        {
            this.countyId = countyId;
            this.reference = reference;
            this.value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapRow"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeMapRow">The instance to copy.</param>
        public NodeMapRow(NodeMapRow? nodeMapRow)
            : base(nodeMapRow)
        {
            if (nodeMapRow is not null)
            {
                countyId = nodeMapRow.countyId;
                reference = nodeMapRow.reference;
                value = nodeMapRow.value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapRow"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeMapRow(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the county part of the building.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the reference of the building inside its county part.
        /// </summary>
        [JsonIgnore]
        public string? Reference => reference;

        /// <summary>
        /// Gets the value, or null for a building of a tile that gave none.
        /// </summary>
        [JsonIgnore]
        public double? Value => value;
    }
}
