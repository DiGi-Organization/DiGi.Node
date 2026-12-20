using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The processor of a machine. A value the tray could not read is null, never 0.
    /// </summary>
    public class CpuSpecification : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Model))]
        private readonly string? model;

        [JsonInclude, JsonPropertyName(nameof(PhysicalCores))]
        private readonly int? physicalCores;

        [JsonInclude, JsonPropertyName(nameof(LogicalProcessors))]
        private readonly int? logicalProcessors;

        [JsonInclude, JsonPropertyName(nameof(BaseClockMHz))]
        private readonly int? baseClockMHz;

        /// <summary>
        /// Initializes a new instance of the <see cref="CpuSpecification"/> class.
        /// </summary>
        /// <param name="model">The name of the processor.</param>
        /// <param name="physicalCores">The number of physical cores.</param>
        /// <param name="logicalProcessors">The number of logical processors.</param>
        /// <param name="baseClockMHz">The base clock in MHz.</param>
        public CpuSpecification(string? model, int? physicalCores, int? logicalProcessors, int? baseClockMHz)
            : base()
        {
            this.model = model;
            this.physicalCores = physicalCores;
            this.logicalProcessors = logicalProcessors;
            this.baseClockMHz = baseClockMHz;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CpuSpecification"/> class as a copy of another instance.
        /// </summary>
        /// <param name="cpuSpecification">The instance to copy, or null for an empty instance.</param>
        public CpuSpecification(CpuSpecification? cpuSpecification)
            : base(cpuSpecification)
        {
            if (cpuSpecification is not null)
            {
                model = cpuSpecification.model;
                physicalCores = cpuSpecification.physicalCores;
                logicalProcessors = cpuSpecification.logicalProcessors;
                baseClockMHz = cpuSpecification.baseClockMHz;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CpuSpecification"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public CpuSpecification(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the processor.
        /// </summary>
        [JsonIgnore]
        public string? Model => model;

        /// <summary>
        /// Gets the number of physical cores.
        /// </summary>
        [JsonIgnore]
        public int? PhysicalCores => physicalCores;

        /// <summary>
        /// Gets the number of logical processors.
        /// </summary>
        [JsonIgnore]
        public int? LogicalProcessors => logicalProcessors;

        /// <summary>
        /// Gets the base clock in MHz.
        /// </summary>
        [JsonIgnore]
        public int? BaseClockMHz => baseClockMHz;
    }
}
