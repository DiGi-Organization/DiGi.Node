using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The heartbeat of a machine.
    /// </summary>
    public class NodeHeartbeatRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(AppVersion))]
        private readonly string? appVersion;

        [JsonInclude, JsonPropertyName(nameof(WorkerVersion))]
        private readonly string? workerVersion;

        [JsonInclude, JsonPropertyName(nameof(RuntimeVersion))]
        private readonly string? runtimeVersion;

        [JsonInclude, JsonPropertyName(nameof(RuntimeApi))]
        private readonly int? runtimeApi;

        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(DisplayName))]
        private readonly string? displayName;

        [JsonInclude, JsonPropertyName(nameof(State))]
        private readonly NodeState state;

        [JsonInclude, JsonPropertyName(nameof(BusyReason))]
        private readonly NodeBusyReason busyReason;

        [JsonInclude, JsonPropertyName(nameof(SandboxOk))]
        private readonly bool? sandboxOk;

        [JsonInclude, JsonPropertyName(nameof(NodeHeldJobs))]
        private readonly List<NodeHeldJob>? nodeHeldJobs;

        [JsonInclude, JsonPropertyName(nameof(Budget))]
        private readonly NodeBudget? budget;

        [JsonInclude, JsonPropertyName(nameof(AvailableMemoryMiB))]
        private readonly int? availableMemoryMiB;

        [JsonInclude, JsonPropertyName(nameof(CpuPercent))]
        private readonly int? cpuPercent;

        [JsonInclude, JsonPropertyName(nameof(SpecificationHash))]
        private readonly string? specificationHash;

        [JsonInclude, JsonPropertyName(nameof(Specification))]
        private readonly NodeSpecification? specification;

        [JsonInclude, JsonPropertyName(nameof(OnBattery))]
        private readonly bool? onBattery;

        [JsonInclude, JsonPropertyName(nameof(DownKbps))]
        private readonly int? downKbps;

        [JsonInclude, JsonPropertyName(nameof(RttMs))]
        private readonly int? rttMs;

        [JsonInclude, JsonPropertyName(nameof(Settings))]
        private readonly NodeHeartbeatSettings? settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatRequest"/> class.
        /// </summary>
        /// <param name="appVersion">The version of the tray application.</param>
        /// <param name="workerVersion">The version of the worker.</param>
        /// <param name="runtimeVersion">The version of the .NET runtime.</param>
        /// <param name="runtimeApi">The version of the runtime interface packages are loaded against.</param>
        /// <param name="machineName">The name of the computer.</param>
        /// <param name="displayName">The name the user gave the machine, or null.</param>
        /// <param name="state">The state of the machine in its own view.</param>
        /// <param name="busyReason">The reason a busy machine claims nothing.</param>
        /// <param name="sandboxOk">The result of the last sandbox check.</param>
        /// <param name="nodeHeldJobs">The jobs the machine holds.</param>
        /// <param name="budget">The machine budget from the tray settings.</param>
        /// <param name="availableMemoryMiB">The free physical memory in MiB.</param>
        /// <param name="cpuPercent">The processor use of the whole machine in percent.</param>
        /// <param name="specificationHash">The hash of the current specification.</param>
        /// <param name="specification">The specification, only when its hash changed or the server asked.</param>
        /// <param name="onBattery">The answer whether the machine runs on battery.</param>
        /// <param name="downKbps">The measured download speed in kbit/s.</param>
        /// <param name="rttMs">The measured round trip in milliseconds.</param>
        /// <param name="settings">The local settings of the tray.</param>
        public NodeHeartbeatRequest(
            string? appVersion,
            string? workerVersion,
            string? runtimeVersion,
            int? runtimeApi,
            string? machineName,
            string? displayName,
            NodeState state,
            NodeBusyReason busyReason,
            bool? sandboxOk,
            IEnumerable<NodeHeldJob>? nodeHeldJobs,
            NodeBudget? budget,
            int? availableMemoryMiB,
            int? cpuPercent,
            string? specificationHash,
            NodeSpecification? specification,
            bool? onBattery,
            int? downKbps,
            int? rttMs,
            NodeHeartbeatSettings? settings)
            : base()
        {
            this.appVersion = appVersion;
            this.workerVersion = workerVersion;
            this.runtimeVersion = runtimeVersion;
            this.runtimeApi = runtimeApi;
            this.machineName = machineName;
            this.displayName = displayName;
            this.state = state;
            this.busyReason = busyReason;
            this.sandboxOk = sandboxOk;
            this.nodeHeldJobs = Core.Query.CloneAndFilterNulls(nodeHeldJobs);
            this.budget = Core.Query.Clone(budget);
            this.availableMemoryMiB = availableMemoryMiB;
            this.cpuPercent = cpuPercent;
            this.specificationHash = specificationHash;
            this.specification = Core.Query.Clone(specification);
            this.onBattery = onBattery;
            this.downKbps = downKbps;
            this.rttMs = rttMs;
            this.settings = Core.Query.Clone(settings);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeHeartbeatRequest">The instance to copy, or null for an empty instance.</param>
        public NodeHeartbeatRequest(NodeHeartbeatRequest? nodeHeartbeatRequest)
            : base(nodeHeartbeatRequest)
        {
            if (nodeHeartbeatRequest is not null)
            {
                appVersion = nodeHeartbeatRequest.appVersion;
                workerVersion = nodeHeartbeatRequest.workerVersion;
                runtimeVersion = nodeHeartbeatRequest.runtimeVersion;
                runtimeApi = nodeHeartbeatRequest.runtimeApi;
                machineName = nodeHeartbeatRequest.machineName;
                displayName = nodeHeartbeatRequest.displayName;
                state = nodeHeartbeatRequest.state;
                busyReason = nodeHeartbeatRequest.busyReason;
                sandboxOk = nodeHeartbeatRequest.sandboxOk;
                nodeHeldJobs = Core.Query.CloneAndFilterNulls(nodeHeartbeatRequest.nodeHeldJobs);
                budget = Core.Query.Clone(nodeHeartbeatRequest.budget);
                availableMemoryMiB = nodeHeartbeatRequest.availableMemoryMiB;
                cpuPercent = nodeHeartbeatRequest.cpuPercent;
                specificationHash = nodeHeartbeatRequest.specificationHash;
                specification = Core.Query.Clone(nodeHeartbeatRequest.specification);
                onBattery = nodeHeartbeatRequest.onBattery;
                downKbps = nodeHeartbeatRequest.downKbps;
                rttMs = nodeHeartbeatRequest.rttMs;
                settings = Core.Query.Clone(nodeHeartbeatRequest.settings);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeHeartbeatRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the version of the tray application.
        /// </summary>
        [JsonIgnore]
        public string? AppVersion => appVersion;

        /// <summary>
        /// Gets the version of the worker.
        /// </summary>
        [JsonIgnore]
        public string? WorkerVersion => workerVersion;

        /// <summary>
        /// Gets the version of the .NET runtime.
        /// </summary>
        [JsonIgnore]
        public string? RuntimeVersion => runtimeVersion;

        /// <summary>
        /// Gets the version of the runtime interface packages are loaded against.
        /// </summary>
        [JsonIgnore]
        public int? RuntimeApi => runtimeApi;

        /// <summary>
        /// Gets the name of the computer.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the name the user gave the machine, or null.
        /// </summary>
        [JsonIgnore]
        public string? DisplayName => displayName;

        /// <summary>
        /// Gets the state of the machine in its own view.
        /// </summary>
        [JsonIgnore]
        public NodeState State => state;

        /// <summary>
        /// Gets the reason a busy machine claims nothing.
        /// </summary>
        [JsonIgnore]
        public NodeBusyReason BusyReason => busyReason;

        /// <summary>
        /// Gets the result of the last sandbox check.
        /// </summary>
        [JsonIgnore]
        public bool? SandboxOk => sandboxOk;

        /// <summary>
        /// Gets the jobs the machine holds.
        /// </summary>
        [JsonIgnore]
        public List<NodeHeldJob>? NodeHeldJobs => Core.Query.CloneAndFilterNulls(nodeHeldJobs);

        /// <summary>
        /// Gets the machine budget from the tray settings.
        /// </summary>
        [JsonIgnore]
        public NodeBudget? Budget => Core.Query.Clone(budget);

        /// <summary>
        /// Gets the free physical memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? AvailableMemoryMiB => availableMemoryMiB;

        /// <summary>
        /// Gets the processor use of the whole machine in percent.
        /// </summary>
        [JsonIgnore]
        public int? CpuPercent => cpuPercent;

        /// <summary>
        /// Gets the hash of the current specification.
        /// </summary>
        [JsonIgnore]
        public string? SpecificationHash => specificationHash;

        /// <summary>
        /// Gets the specification, only when its hash changed or the server asked.
        /// </summary>
        [JsonIgnore]
        public NodeSpecification? Specification => Core.Query.Clone(specification);

        /// <summary>
        /// Gets the answer whether the machine runs on battery.
        /// </summary>
        [JsonIgnore]
        public bool? OnBattery => onBattery;

        /// <summary>
        /// Gets the measured download speed in kbit/s.
        /// </summary>
        [JsonIgnore]
        public int? DownKbps => downKbps;

        /// <summary>
        /// Gets the measured round trip in milliseconds.
        /// </summary>
        [JsonIgnore]
        public int? RttMs => rttMs;

        /// <summary>
        /// Gets the local settings of the tray.
        /// </summary>
        [JsonIgnore]
        public NodeHeartbeatSettings? Settings => Core.Query.Clone(settings);
    }
}