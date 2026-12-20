using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a package needs from a machine: the minimum is enforced, the recommendation is advice.
    /// </summary>
    public class PackageRequirements : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Minimum))]
        private readonly MachineRequirement? minimum;

        [JsonInclude, JsonPropertyName(nameof(Recommended))]
        private readonly MachineRequirement? recommended;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageRequirements"/> class.
        /// </summary>
        /// <param name="minimum">The minimum.</param>
        /// <param name="recommended">The recommendation.</param>
        public PackageRequirements(MachineRequirement? minimum, MachineRequirement? recommended)
            : base()
        {
            this.minimum = Core.Query.Clone(minimum);
            this.recommended = Core.Query.Clone(recommended);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageRequirements"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageRequirements">The instance to copy, or null for an empty instance.</param>
        public PackageRequirements(PackageRequirements? packageRequirements)
            : base(packageRequirements)
        {
            if (packageRequirements is not null)
            {
                minimum = Core.Query.Clone(packageRequirements.minimum);
                recommended = Core.Query.Clone(packageRequirements.recommended);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageRequirements"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageRequirements(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the minimum.
        /// </summary>
        [JsonIgnore]
        public MachineRequirement? Minimum => Core.Query.Clone(minimum);

        /// <summary>
        /// Gets the recommendation.
        /// </summary>
        [JsonIgnore]
        public MachineRequirement? Recommended => Core.Query.Clone(recommended);
    }
}
