using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a machine can do, as its tray reports it. It describes capacity, never identity: no serial numbers, addresses or user names. A value that could not be read is null.
    /// </summary>
    public class NodeSpecification : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Cpu))]
        private readonly CpuSpecification? cpu;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int? memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(Gpus))]
        private readonly List<GpuSpecification>? gpus;

        [JsonInclude, JsonPropertyName(nameof(FreeDiskGiB))]
        private readonly int? freeDiskGiB;

        [JsonInclude, JsonPropertyName(nameof(OsVersion))]
        private readonly string? osVersion;

        [JsonInclude, JsonPropertyName(nameof(OsBuild))]
        private readonly int? osBuild;

        [JsonInclude, JsonPropertyName(nameof(OsUpdatedAt))]
        private readonly DateTimeOffset? osUpdatedAt;

        [JsonInclude, JsonPropertyName(nameof(DotNetRuntime))]
        private readonly string? dotNetRuntime;

        [JsonInclude, JsonPropertyName(nameof(HasBattery))]
        private readonly bool? hasBattery;

        [JsonInclude, JsonPropertyName(nameof(Benchmark))]
        private readonly BenchmarkSpecification? benchmark;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSpecification"/> class.
        /// </summary>
        /// <param name="cpuSpecification">The processor.</param>
        /// <param name="memoryMiB">The physical memory in MiB.</param>
        /// <param name="gpuSpecifications">The graphics adapters, without software adapters.</param>
        /// <param name="freeDiskGiB">The free space of the data volume in whole GiB.</param>
        /// <param name="osVersion">The name of the Windows version.</param>
        /// <param name="osBuild">The Windows build number.</param>
        /// <param name="osUpdatedAt">The day of the last Windows quality update.</param>
        /// <param name="dotNetRuntime">The version of the .NET runtime.</param>
        /// <param name="hasBattery">The answer whether the machine has a battery.</param>
        /// <param name="benchmarkSpecification">The last benchmark result.</param>
        public NodeSpecification(
            CpuSpecification? cpuSpecification,
            int? memoryMiB,
            IEnumerable<GpuSpecification>? gpuSpecifications,
            int? freeDiskGiB,
            string? osVersion,
            int? osBuild,
            DateTimeOffset? osUpdatedAt,
            string? dotNetRuntime,
            bool? hasBattery,
            BenchmarkSpecification? benchmarkSpecification)
            : base()
        {
            cpu = Core.Query.Clone(cpuSpecification);
            this.memoryMiB = memoryMiB;
            gpus = Core.Query.CloneAndFilterNulls(gpuSpecifications);
            this.freeDiskGiB = freeDiskGiB;
            this.osVersion = osVersion;
            this.osBuild = osBuild;
            this.osUpdatedAt = osUpdatedAt;
            this.dotNetRuntime = dotNetRuntime;
            this.hasBattery = hasBattery;
            benchmark = Core.Query.Clone(benchmarkSpecification);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSpecification"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSpecification">The instance to copy, or null for an empty instance.</param>
        public NodeSpecification(NodeSpecification? nodeSpecification)
            : base(nodeSpecification)
        {
            if (nodeSpecification is not null)
            {
                cpu = Core.Query.Clone(nodeSpecification.cpu);
                memoryMiB = nodeSpecification.memoryMiB;
                gpus = Core.Query.CloneAndFilterNulls(nodeSpecification.gpus);
                freeDiskGiB = nodeSpecification.freeDiskGiB;
                osVersion = nodeSpecification.osVersion;
                osBuild = nodeSpecification.osBuild;
                osUpdatedAt = nodeSpecification.osUpdatedAt;
                dotNetRuntime = nodeSpecification.dotNetRuntime;
                hasBattery = nodeSpecification.hasBattery;
                benchmark = Core.Query.Clone(nodeSpecification.benchmark);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSpecification"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSpecification(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the processor.
        /// </summary>
        [JsonIgnore]
        public CpuSpecification? Cpu => Core.Query.Clone(cpu);

        /// <summary>
        /// Gets the physical memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the graphics adapters, without software adapters.
        /// </summary>
        [JsonIgnore]
        public List<GpuSpecification>? Gpus => Core.Query.CloneAndFilterNulls(gpus);

        /// <summary>
        /// Gets the free space of the data volume in whole GiB.
        /// </summary>
        [JsonIgnore]
        public int? FreeDiskGiB => freeDiskGiB;

        /// <summary>
        /// Gets the name of the Windows version.
        /// </summary>
        [JsonIgnore]
        public string? OsVersion => osVersion;

        /// <summary>
        /// Gets the Windows build number.
        /// </summary>
        [JsonIgnore]
        public int? OsBuild => osBuild;

        /// <summary>
        /// Gets the day of the last Windows quality update.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? OsUpdatedAt => osUpdatedAt;

        /// <summary>
        /// Gets the version of the .NET runtime.
        /// </summary>
        [JsonIgnore]
        public string? DotNetRuntime => dotNetRuntime;

        /// <summary>
        /// Gets the answer whether the machine has a battery.
        /// </summary>
        [JsonIgnore]
        public bool? HasBattery => hasBattery;

        /// <summary>
        /// Gets the last benchmark result.
        /// </summary>
        [JsonIgnore]
        public BenchmarkSpecification? Benchmark => Core.Query.Clone(benchmark);
    }
}
