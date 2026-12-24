using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One value a step gives for every building on a map (25 §5.2).
    /// </summary>
    public class PackageMapValue : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Column))]
        private readonly string? column;

        [JsonInclude, JsonPropertyName(nameof(Label))]
        private readonly string? label;

        [JsonInclude, JsonPropertyName(nameof(Unit))]
        private readonly string? unit;

        [JsonInclude, JsonPropertyName(nameof(Scale))]
        private readonly PackageMapScale scale;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageMapValue"/> class.
        /// </summary>
        /// <param name="column">The column of the file.</param>
        /// <param name="label">What the user reads.</param>
        /// <param name="unit">The unit, or null for a number without one.</param>
        /// <param name="packageMapScale">How the values are coloured.</param>
        public PackageMapValue(string? column, string? label, string? unit, PackageMapScale packageMapScale)
            : base()
        {
            this.column = column;
            this.label = label;
            this.unit = unit;
            scale = packageMapScale;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageMapValue"/> class.
        /// </summary>
        /// <param name="packageMapValue">The value to copy.</param>
        public PackageMapValue(PackageMapValue? packageMapValue)
            : base(packageMapValue)
        {
            if (packageMapValue is not null)
            {
                column = packageMapValue.column;
                label = packageMapValue.label;
                unit = packageMapValue.unit;
                scale = packageMapValue.scale;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageMapValue"/> class.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the value.</param>
        public PackageMapValue(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the column of the file.
        /// </summary>
        [JsonIgnore]
        public string? Column => column;

        /// <summary>
        /// Gets what the user reads.
        /// </summary>
        [JsonIgnore]
        public string? Label => label;

        /// <summary>
        /// Gets how the values are coloured.
        /// </summary>
        [JsonIgnore]
        public PackageMapScale Scale => scale;

        /// <summary>
        /// Gets the unit, or null for a number without one.
        /// </summary>
        [JsonIgnore]
        public string? Unit => unit;
    }
}
