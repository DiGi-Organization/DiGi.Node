using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One set of values a machine is compared with. A null value is not compared.
    /// </summary>
    public class MachineRequirement : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(LogicalProcessors))]
        private readonly int? logicalProcessors;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int? memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(FreeDiskGiB))]
        private readonly int? freeDiskGiB;

        [JsonInclude, JsonPropertyName(nameof(Gpu))]
        private readonly bool? gpu;

        [JsonInclude, JsonPropertyName(nameof(GpuMemoryMiB))]
        private readonly int? gpuMemoryMiB;

        [JsonInclude, JsonPropertyName(nameof(BenchmarkMultiThread))]
        private readonly int? benchmarkMultiThread;

        [JsonInclude, JsonPropertyName(nameof(DownKbps))]
        private readonly int? downKbps;

        [JsonInclude, JsonPropertyName(nameof(AllowOnBattery))]
        private readonly bool? allowOnBattery;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineRequirement"/> class.
        /// </summary>
        /// <param name="logicalProcessors">The number of logical processors jobs may use.</param>
        /// <param name="memoryMiB">The physical memory in MiB.</param>
        /// <param name="freeDiskGiB">The free disk space in GiB.</param>
        /// <param name="gpu">The need for a GPU with Direct3D 12.</param>
        /// <param name="gpuMemoryMiB">The dedicated GPU memory in MiB; it implies a GPU.</param>
        /// <param name="benchmarkMultiThread">The multi-thread benchmark score.</param>
        /// <param name="downKbps">The download speed in kbit/s; only a recommendation, ignored in a minimum.</param>
        /// <param name="allowOnBattery">The permission to run on battery; counts only in a minimum, and null means true.</param>
        public MachineRequirement(
            int? logicalProcessors,
            int? memoryMiB,
            int? freeDiskGiB,
            bool? gpu,
            int? gpuMemoryMiB,
            int? benchmarkMultiThread,
            int? downKbps,
            bool? allowOnBattery)
            : base()
        {
            this.logicalProcessors = logicalProcessors;
            this.memoryMiB = memoryMiB;
            this.freeDiskGiB = freeDiskGiB;
            this.gpu = gpu;
            this.gpuMemoryMiB = gpuMemoryMiB;
            this.benchmarkMultiThread = benchmarkMultiThread;
            this.downKbps = downKbps;
            this.allowOnBattery = allowOnBattery;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineRequirement"/> class as a copy of another instance.
        /// </summary>
        /// <param name="machineRequirement">The instance to copy, or null for an empty instance.</param>
        public MachineRequirement(MachineRequirement? machineRequirement)
            : base(machineRequirement)
        {
            if (machineRequirement is not null)
            {
                logicalProcessors = machineRequirement.logicalProcessors;
                memoryMiB = machineRequirement.memoryMiB;
                freeDiskGiB = machineRequirement.freeDiskGiB;
                gpu = machineRequirement.gpu;
                gpuMemoryMiB = machineRequirement.gpuMemoryMiB;
                benchmarkMultiThread = machineRequirement.benchmarkMultiThread;
                downKbps = machineRequirement.downKbps;
                allowOnBattery = machineRequirement.allowOnBattery;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineRequirement"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public MachineRequirement(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of logical processors jobs may use.
        /// </summary>
        [JsonIgnore]
        public int? LogicalProcessors => logicalProcessors;

        /// <summary>
        /// Gets the physical memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the free disk space in GiB.
        /// </summary>
        [JsonIgnore]
        public int? FreeDiskGiB => freeDiskGiB;

        /// <summary>
        /// Gets the need for a GPU with Direct3D 12.
        /// </summary>
        [JsonIgnore]
        public bool? Gpu => gpu;

        /// <summary>
        /// Gets the dedicated GPU memory in MiB; it implies a GPU.
        /// </summary>
        [JsonIgnore]
        public int? GpuMemoryMiB => gpuMemoryMiB;

        /// <summary>
        /// Gets the multi-thread benchmark score.
        /// </summary>
        [JsonIgnore]
        public int? BenchmarkMultiThread => benchmarkMultiThread;

        /// <summary>
        /// Gets the download speed in kbit/s; only a recommendation, ignored in a minimum.
        /// </summary>
        [JsonIgnore]
        public int? DownKbps => downKbps;

        /// <summary>
        /// Gets the permission to run on battery; counts only in a minimum, and null means true.
        /// </summary>
        [JsonIgnore]
        public bool? AllowOnBattery => allowOnBattery;
    }
}
