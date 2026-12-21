using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The limits of a claimed job.
    /// </summary>
    public class NodeJobLimits : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(WallClockMinutes))]
        private readonly int? wallClockMinutes;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int? memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(MaxCpuPercent))]
        private readonly int? maxCpuPercent;

        [JsonInclude, JsonPropertyName(nameof(OutputMiB))]
        private readonly int? outputMiB;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobLimits"/> class.
        /// </summary>
        /// <param name="wallClockMinutes">The longest run time in minutes, or null when it is unlimited.</param>
        /// <param name="memoryMiB">The memory limit in MiB, or null when it is unlimited.</param>
        /// <param name="maxCpuPercent">The largest share of the processor in percent, or null when it is unlimited.</param>
        /// <param name="outputMiB">The largest output in MiB, or null when it is unlimited.</param>
        public NodeJobLimits(int? wallClockMinutes, int? memoryMiB, int? maxCpuPercent, int? outputMiB)
            : base()
        {
            this.wallClockMinutes = wallClockMinutes;
            this.memoryMiB = memoryMiB;
            this.maxCpuPercent = maxCpuPercent;
            this.outputMiB = outputMiB;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobLimits"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobLimits">The instance to copy, or null for an empty instance.</param>
        public NodeJobLimits(NodeJobLimits? nodeJobLimits)
            : base(nodeJobLimits)
        {
            if (nodeJobLimits is not null)
            {
                wallClockMinutes = nodeJobLimits.wallClockMinutes;
                memoryMiB = nodeJobLimits.memoryMiB;
                maxCpuPercent = nodeJobLimits.maxCpuPercent;
                outputMiB = nodeJobLimits.outputMiB;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobLimits"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobLimits(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the longest run time in minutes, or null when it is unlimited.
        /// </summary>
        [JsonIgnore]
        public int? WallClockMinutes => wallClockMinutes;

        /// <summary>
        /// Gets the memory limit in MiB, or null when it is unlimited.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the largest share of the processor in percent, or null when it is unlimited.
        /// </summary>
        [JsonIgnore]
        public int? MaxCpuPercent => maxCpuPercent;

        /// <summary>
        /// Gets the largest output in MiB, or null when it is unlimited.
        /// </summary>
        [JsonIgnore]
        public int? OutputMiB => outputMiB;
    }
}