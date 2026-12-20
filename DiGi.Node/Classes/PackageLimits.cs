using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The limits of one job of a package.
    /// </summary>
    public class PackageLimits : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(WallClockMinutes))]
        private readonly int? wallClockMinutes;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int? memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(MemoryMaxMiB))]
        private readonly int? memoryMaxMiB;

        [JsonInclude, JsonPropertyName(nameof(OutputMiB))]
        private readonly int? outputMiB;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageLimits"/> class.
        /// </summary>
        /// <param name="wallClockMinutes">The longest run time in minutes; required.</param>
        /// <param name="memoryMiB">The memory limit in MiB, also the reservation; required.</param>
        /// <param name="memoryMaxMiB">The value in MiB one job may be raised to, or null when it may not be raised.</param>
        /// <param name="outputMiB">The most all outputs may take together, compressed, in MiB; required for a step.</param>
        public PackageLimits(int? wallClockMinutes, int? memoryMiB, int? memoryMaxMiB, int? outputMiB)
            : base()
        {
            this.wallClockMinutes = wallClockMinutes;
            this.memoryMiB = memoryMiB;
            this.memoryMaxMiB = memoryMaxMiB;
            this.outputMiB = outputMiB;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageLimits"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageLimits">The instance to copy, or null for an empty instance.</param>
        public PackageLimits(PackageLimits? packageLimits)
            : base(packageLimits)
        {
            if (packageLimits is not null)
            {
                wallClockMinutes = packageLimits.wallClockMinutes;
                memoryMiB = packageLimits.memoryMiB;
                memoryMaxMiB = packageLimits.memoryMaxMiB;
                outputMiB = packageLimits.outputMiB;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageLimits"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageLimits(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the longest run time in minutes; required.
        /// </summary>
        [JsonIgnore]
        public int? WallClockMinutes => wallClockMinutes;

        /// <summary>
        /// Gets the memory limit in MiB, also the reservation; required.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the value in MiB one job may be raised to, or null when it may not be raised.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMaxMiB => memoryMaxMiB;

        /// <summary>
        /// Gets the most all outputs may take together, compressed, in MiB; required for a step.
        /// </summary>
        [JsonIgnore]
        public int? OutputMiB => outputMiB;
    }
}
