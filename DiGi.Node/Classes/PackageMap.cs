using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The results of a step on a map: the output that holds the file, and what its columns mean (25 §5.2).
    /// </summary>
    public class PackageMap : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Output))]
        private readonly string? output;

        [JsonInclude, JsonPropertyName(nameof(Values))]
        private readonly List<PackageMapValue>? values;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageMap"/> class.
        /// </summary>
        /// <param name="output">The name of the output that holds the file.</param>
        /// <param name="packageMapValues">The values of the file, in the order of its columns.</param>
        public PackageMap(string? output, IEnumerable<PackageMapValue>? packageMapValues)
            : base()
        {
            this.output = output;
            values = Core.Query.CloneAndFilterNulls(packageMapValues);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageMap"/> class.
        /// </summary>
        /// <param name="packageMap">The map to copy.</param>
        public PackageMap(PackageMap? packageMap)
            : base(packageMap)
        {
            if (packageMap is not null)
            {
                output = packageMap.output;
                values = Core.Query.CloneAndFilterNulls(packageMap.values);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageMap"/> class.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the map.</param>
        public PackageMap(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the output that holds the file.
        /// </summary>
        [JsonIgnore]
        public string? Output => output;

        /// <summary>
        /// Gets a copy of the values of the file, in the order of its columns.
        /// </summary>
        [JsonIgnore]
        public List<PackageMapValue>? Values => Core.Query.CloneAndFilterNulls(values);
    }
}
