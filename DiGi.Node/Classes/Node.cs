using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A machine paired with an account, with the values of its last heartbeat. It carries no key and no token. Its status is derived by <see cref="DiGi.Node.Query.NodeStatus"/> and not part of it.
    /// </summary>
    public class Node : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int userId;

        [JsonInclude, JsonPropertyName(nameof(Email))]
        private readonly string? email;

        [JsonInclude, JsonPropertyName(nameof(KeyKind))]
        private readonly NodeKeyKind keyKind;

        [JsonInclude, JsonPropertyName(nameof(KeyCreatedAt))]
        private readonly DateTimeOffset? keyCreatedAt;

        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(DisplayName))]
        private readonly string? displayName;

        [JsonInclude, JsonPropertyName(nameof(AppVersion))]
        private readonly string? appVersion;

        [JsonInclude, JsonPropertyName(nameof(WorkerVersion))]
        private readonly string? workerVersion;

        [JsonInclude, JsonPropertyName(nameof(RuntimeApi))]
        private readonly int? runtimeApi;

        [JsonInclude, JsonPropertyName(nameof(Specification))]
        private readonly NodeSpecification? specification;

        [JsonInclude, JsonPropertyName(nameof(SpecificationAt))]
        private readonly DateTimeOffset? specificationAt;

        [JsonInclude, JsonPropertyName(nameof(Budget))]
        private readonly NodeBudget? budget;

        [JsonInclude, JsonPropertyName(nameof(MaxCpuPercent))]
        private readonly int? maxCpuPercent;

        [JsonInclude, JsonPropertyName(nameof(OnBattery))]
        private readonly bool? onBattery;

        [JsonInclude, JsonPropertyName(nameof(RunOnBattery))]
        private readonly bool? runOnBattery;

        [JsonInclude, JsonPropertyName(nameof(CpuPercent))]
        private readonly int? cpuPercent;

        [JsonInclude, JsonPropertyName(nameof(AvailableMemoryMiB))]
        private readonly int? availableMemoryMiB;

        [JsonInclude, JsonPropertyName(nameof(DownKbps))]
        private readonly int? downKbps;

        [JsonInclude, JsonPropertyName(nameof(RttMs))]
        private readonly int? rttMs;

        [JsonInclude, JsonPropertyName(nameof(SandboxOk))]
        private readonly bool? sandboxOk;

        [JsonInclude, JsonPropertyName(nameof(State))]
        private readonly NodeState state;

        [JsonInclude, JsonPropertyName(nameof(BusyReason))]
        private readonly NodeBusyReason busyReason;

        [JsonInclude, JsonPropertyName(nameof(AcceptSharedJobs))]
        private readonly bool acceptSharedJobs;

        [JsonInclude, JsonPropertyName(nameof(OwnerJobsFirst))]
        private readonly bool ownerJobsFirst;

        [JsonInclude, JsonPropertyName(nameof(LastSeenAt))]
        private readonly DateTimeOffset? lastSeenAt;

        [JsonInclude, JsonPropertyName(nameof(DisputedAt))]
        private readonly DateTimeOffset? disputedAt;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(RevokedAt))]
        private readonly DateTimeOffset? revokedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// </summary>
        /// <param name="id">The id of the machine.</param>
        /// <param name="userId">The id of the account that paired the machine.</param>
        /// <param name="email">The display copy of the e-mail address of that account.</param>
        /// <param name="keyKind">The place the machine keeps its key, as reported.</param>
        /// <param name="keyCreatedAt">The time the current key was created.</param>
        /// <param name="machineName">The name of the machine as Windows reports it.</param>
        /// <param name="displayName">The name the user gave the machine, or null to use the machine name.</param>
        /// <param name="appVersion">The version of the tray application.</param>
        /// <param name="workerVersion">The version of the worker.</param>
        /// <param name="runtimeApi">The highest runtime API version the worker supports.</param>
        /// <param name="nodeSpecification">The machine specification.</param>
        /// <param name="specificationAt">The time the specification was reported.</param>
        /// <param name="nodeBudget">The machine budget.</param>
        /// <param name="maxCpuPercent">The processor share for all jobs in percent.</param>
        /// <param name="onBattery">The live answer whether the machine is on battery.</param>
        /// <param name="runOnBattery">The tray setting whether jobs run on battery.</param>
        /// <param name="cpuPercent">The live processor load of the whole machine in percent.</param>
        /// <param name="availableMemoryMiB">The free physical memory in MiB.</param>
        /// <param name="downKbps">The measured download speed in kbit/s.</param>
        /// <param name="rttMs">The measured round-trip time in milliseconds.</param>
        /// <param name="sandboxOk">The result of the last sandbox check.</param>
        /// <param name="nodeState">The state the node reports.</param>
        /// <param name="nodeBusyReason">The reason a busy node claims nothing.</param>
        /// <param name="acceptSharedJobs">The consent given at the machine to jobs of other accounts.</param>
        /// <param name="ownerJobsFirst">The tray setting whether jobs of the owners come first.</param>
        /// <param name="lastSeenAt">The time of the last request of the machine.</param>
        /// <param name="disputedAt">The time a server check disagreed with the results of the machine.</param>
        /// <param name="createdAt">The time the machine was paired.</param>
        /// <param name="revokedAt">The time the machine was removed.</param>
        public Node(
            Guid id,
            int userId,
            string? email,
            NodeKeyKind keyKind,
            DateTimeOffset? keyCreatedAt,
            string? machineName,
            string? displayName,
            string? appVersion,
            string? workerVersion,
            int? runtimeApi,
            NodeSpecification? nodeSpecification,
            DateTimeOffset? specificationAt,
            NodeBudget? nodeBudget,
            int? maxCpuPercent,
            bool? onBattery,
            bool? runOnBattery,
            int? cpuPercent,
            int? availableMemoryMiB,
            int? downKbps,
            int? rttMs,
            bool? sandboxOk,
            NodeState nodeState,
            NodeBusyReason nodeBusyReason,
            bool acceptSharedJobs,
            bool ownerJobsFirst,
            DateTimeOffset? lastSeenAt,
            DateTimeOffset? disputedAt,
            DateTimeOffset? createdAt,
            DateTimeOffset? revokedAt)
            : base()
        {
            this.id = id;
            this.userId = userId;
            this.email = email;
            this.keyKind = keyKind;
            this.keyCreatedAt = keyCreatedAt;
            this.machineName = machineName;
            this.displayName = displayName;
            this.appVersion = appVersion;
            this.workerVersion = workerVersion;
            this.runtimeApi = runtimeApi;
            specification = Core.Query.Clone(nodeSpecification);
            this.specificationAt = specificationAt;
            budget = Core.Query.Clone(nodeBudget);
            this.maxCpuPercent = maxCpuPercent;
            this.onBattery = onBattery;
            this.runOnBattery = runOnBattery;
            this.cpuPercent = cpuPercent;
            this.availableMemoryMiB = availableMemoryMiB;
            this.downKbps = downKbps;
            this.rttMs = rttMs;
            this.sandboxOk = sandboxOk;
            state = nodeState;
            busyReason = nodeBusyReason;
            this.acceptSharedJobs = acceptSharedJobs;
            this.ownerJobsFirst = ownerJobsFirst;
            this.lastSeenAt = lastSeenAt;
            this.disputedAt = disputedAt;
            this.createdAt = createdAt;
            this.revokedAt = revokedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class as a copy of another instance.
        /// </summary>
        /// <param name="node">The instance to copy, or null for an empty instance.</param>
        public Node(Node? node)
            : base(node)
        {
            if (node is not null)
            {
                id = node.id;
                userId = node.userId;
                email = node.email;
                keyKind = node.keyKind;
                keyCreatedAt = node.keyCreatedAt;
                machineName = node.machineName;
                displayName = node.displayName;
                appVersion = node.appVersion;
                workerVersion = node.workerVersion;
                runtimeApi = node.runtimeApi;
                specification = Core.Query.Clone(node.specification);
                specificationAt = node.specificationAt;
                budget = Core.Query.Clone(node.budget);
                maxCpuPercent = node.maxCpuPercent;
                onBattery = node.onBattery;
                runOnBattery = node.runOnBattery;
                cpuPercent = node.cpuPercent;
                availableMemoryMiB = node.availableMemoryMiB;
                downKbps = node.downKbps;
                rttMs = node.rttMs;
                sandboxOk = node.sandboxOk;
                state = node.state;
                busyReason = node.busyReason;
                acceptSharedJobs = node.acceptSharedJobs;
                ownerJobsFirst = node.ownerJobsFirst;
                lastSeenAt = node.lastSeenAt;
                disputedAt = node.disputedAt;
                createdAt = node.createdAt;
                revokedAt = node.revokedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public Node(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the machine.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the id of the account that paired the machine.
        /// </summary>
        [JsonIgnore]
        public int UserId => userId;

        /// <summary>
        /// Gets the display copy of the e-mail address of that account.
        /// </summary>
        [JsonIgnore]
        public string? Email => email;

        /// <summary>
        /// Gets the place the machine keeps its key, as reported.
        /// </summary>
        [JsonIgnore]
        public NodeKeyKind KeyKind => keyKind;

        /// <summary>
        /// Gets the time the current key was created.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? KeyCreatedAt => keyCreatedAt;

        /// <summary>
        /// Gets the name of the machine as Windows reports it.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the name the user gave the machine, or null to use the machine name.
        /// </summary>
        [JsonIgnore]
        public string? DisplayName => displayName;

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
        /// Gets the highest runtime API version the worker supports.
        /// </summary>
        [JsonIgnore]
        public int? RuntimeApi => runtimeApi;

        /// <summary>
        /// Gets the machine specification.
        /// </summary>
        [JsonIgnore]
        public NodeSpecification? Specification => Core.Query.Clone(specification);

        /// <summary>
        /// Gets the time the specification was reported.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? SpecificationAt => specificationAt;

        /// <summary>
        /// Gets the machine budget.
        /// </summary>
        [JsonIgnore]
        public NodeBudget? Budget => Core.Query.Clone(budget);

        /// <summary>
        /// Gets the processor share for all jobs in percent.
        /// </summary>
        [JsonIgnore]
        public int? MaxCpuPercent => maxCpuPercent;

        /// <summary>
        /// Gets the live answer whether the machine is on battery.
        /// </summary>
        [JsonIgnore]
        public bool? OnBattery => onBattery;

        /// <summary>
        /// Gets the tray setting whether jobs run on battery.
        /// </summary>
        [JsonIgnore]
        public bool? RunOnBattery => runOnBattery;

        /// <summary>
        /// Gets the live processor load of the whole machine in percent.
        /// </summary>
        [JsonIgnore]
        public int? CpuPercent => cpuPercent;

        /// <summary>
        /// Gets the free physical memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? AvailableMemoryMiB => availableMemoryMiB;

        /// <summary>
        /// Gets the measured download speed in kbit/s.
        /// </summary>
        [JsonIgnore]
        public int? DownKbps => downKbps;

        /// <summary>
        /// Gets the measured round-trip time in milliseconds.
        /// </summary>
        [JsonIgnore]
        public int? RttMs => rttMs;

        /// <summary>
        /// Gets the result of the last sandbox check.
        /// </summary>
        [JsonIgnore]
        public bool? SandboxOk => sandboxOk;

        /// <summary>
        /// Gets the state the node reports.
        /// </summary>
        [JsonIgnore]
        public NodeState State => state;

        /// <summary>
        /// Gets the reason a busy node claims nothing.
        /// </summary>
        [JsonIgnore]
        public NodeBusyReason BusyReason => busyReason;

        /// <summary>
        /// Gets the consent given at the machine to jobs of other accounts.
        /// </summary>
        [JsonIgnore]
        public bool AcceptSharedJobs => acceptSharedJobs;

        /// <summary>
        /// Gets the tray setting whether jobs of the owners come first.
        /// </summary>
        [JsonIgnore]
        public bool OwnerJobsFirst => ownerJobsFirst;

        /// <summary>
        /// Gets the time of the last request of the machine.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? LastSeenAt => lastSeenAt;

        /// <summary>
        /// Gets the time a server check disagreed with the results of the machine.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? DisputedAt => disputedAt;

        /// <summary>
        /// Gets the time the machine was paired.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time the machine was removed.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? RevokedAt => revokedAt;
    }
}
