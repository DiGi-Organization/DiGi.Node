using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The local settings of the tray, sent with a heartbeat.
    /// </summary>
    public class NodeHeartbeatSettings : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(MaxCpuPercent))]
        private readonly int? maxCpuPercent;

        [JsonInclude, JsonPropertyName(nameof(MaxMemoryPercent))]
        private readonly int? maxMemoryPercent;

        [JsonInclude, JsonPropertyName(nameof(OnlyWhenIdle))]
        private readonly bool onlyWhenIdle;

        [JsonInclude, JsonPropertyName(nameof(RunOnBattery))]
        private readonly bool runOnBattery;

        [JsonInclude, JsonPropertyName(nameof(AcceptSharedJobs))]
        private readonly bool acceptSharedJobs;

        [JsonInclude, JsonPropertyName(nameof(OwnerJobsFirst))]
        private readonly bool ownerJobsFirst;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatSettings"/> class.
        /// </summary>
        /// <param name="maxCpuPercent">The largest share of the processor jobs may use in percent, or null when it is unknown.</param>
        /// <param name="maxMemoryPercent">The largest share of the memory jobs may use in percent, or null when it is unknown.</param>
        /// <param name="onlyWhenIdle">Whether jobs run only while nobody uses the PC.</param>
        /// <param name="runOnBattery">Whether jobs run on battery.</param>
        /// <param name="acceptSharedJobs">Whether jobs of other accounts are taken; in a heartbeat it can only switch sharing off.</param>
        /// <param name="ownerJobsFirst">Whether jobs of the owner go first.</param>
        public NodeHeartbeatSettings(int? maxCpuPercent, int? maxMemoryPercent, bool onlyWhenIdle, bool runOnBattery, bool acceptSharedJobs, bool ownerJobsFirst)
            : base()
        {
            this.maxCpuPercent = maxCpuPercent;
            this.maxMemoryPercent = maxMemoryPercent;
            this.onlyWhenIdle = onlyWhenIdle;
            this.runOnBattery = runOnBattery;
            this.acceptSharedJobs = acceptSharedJobs;
            this.ownerJobsFirst = ownerJobsFirst;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatSettings"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeHeartbeatSettings">The instance to copy, or null for an empty instance.</param>
        public NodeHeartbeatSettings(NodeHeartbeatSettings? nodeHeartbeatSettings)
            : base(nodeHeartbeatSettings)
        {
            if (nodeHeartbeatSettings is not null)
            {
                maxCpuPercent = nodeHeartbeatSettings.maxCpuPercent;
                maxMemoryPercent = nodeHeartbeatSettings.maxMemoryPercent;
                onlyWhenIdle = nodeHeartbeatSettings.onlyWhenIdle;
                runOnBattery = nodeHeartbeatSettings.runOnBattery;
                acceptSharedJobs = nodeHeartbeatSettings.acceptSharedJobs;
                ownerJobsFirst = nodeHeartbeatSettings.ownerJobsFirst;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatSettings"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeHeartbeatSettings(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the largest share of the processor jobs may use in percent, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public int? MaxCpuPercent => maxCpuPercent;

        /// <summary>
        /// Gets the largest share of the memory jobs may use in percent, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public int? MaxMemoryPercent => maxMemoryPercent;

        /// <summary>
        /// Gets whether jobs run only while nobody uses the PC.
        /// </summary>
        [JsonIgnore]
        public bool OnlyWhenIdle => onlyWhenIdle;

        /// <summary>
        /// Gets whether jobs run on battery.
        /// </summary>
        [JsonIgnore]
        public bool RunOnBattery => runOnBattery;

        /// <summary>
        /// Gets whether jobs of other accounts are taken; in a heartbeat it can only switch sharing off.
        /// </summary>
        [JsonIgnore]
        public bool AcceptSharedJobs => acceptSharedJobs;

        /// <summary>
        /// Gets whether jobs of the owner go first.
        /// </summary>
        [JsonIgnore]
        public bool OwnerJobsFirst => ownerJobsFirst;
    }
}