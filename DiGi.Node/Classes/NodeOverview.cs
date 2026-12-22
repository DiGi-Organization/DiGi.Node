using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A machine as its user sees it, with what the server derives.
    /// </summary>
    public class NodeOverview : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Node))]
        private readonly Node? node;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeStatus status;

        [JsonInclude, JsonPropertyName(nameof(LoadLevel))]
        private readonly NodeLoadLevel loadLevel;

        [JsonInclude, JsonPropertyName(nameof(Role))]
        private readonly NodeAccessRole role;

        [JsonInclude, JsonPropertyName(nameof(IsDefault))]
        private readonly bool isDefault;

        [JsonInclude, JsonPropertyName(nameof(RunningJobCount))]
        private readonly int? runningJobCount;

        [JsonInclude, JsonPropertyName(nameof(ReservedThreads))]
        private readonly int? reservedThreads;

        [JsonInclude, JsonPropertyName(nameof(ReservedMemoryMiB))]
        private readonly int? reservedMemoryMiB;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOverview"/> class.
        /// </summary>
        /// <param name="node">The machine, or null when it is unknown.</param>
        /// <param name="status">The status of the machine.</param>
        /// <param name="loadLevel">The level of the processor use.</param>
        /// <param name="role">The role of the caller on the machine.</param>
        /// <param name="isDefault">A value indicating whether it is the default machine of the caller.</param>
        /// <param name="runningJobCount">The number of jobs the machine runs now, or null when it is unknown.</param>
        /// <param name="reservedThreads">The threads of the machine budget those jobs hold, or null when it is unknown.</param>
        /// <param name="reservedMemoryMiB">The memory of the machine budget those jobs hold in MiB, or null when it is unknown.</param>
        public NodeOverview(
            Node? node,
            NodeStatus status,
            NodeLoadLevel loadLevel,
            NodeAccessRole role,
            bool isDefault,
            int? runningJobCount,
            int? reservedThreads,
            int? reservedMemoryMiB)
            : base()
        {
            this.node = Core.Query.Clone(node);
            this.status = status;
            this.loadLevel = loadLevel;
            this.role = role;
            this.isDefault = isDefault;
            this.runningJobCount = runningJobCount;
            this.reservedThreads = reservedThreads;
            this.reservedMemoryMiB = reservedMemoryMiB;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOverview"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeOverview">The instance to copy, or null for an empty instance.</param>
        public NodeOverview(NodeOverview? nodeOverview)
            : base(nodeOverview)
        {
            if (nodeOverview is not null)
            {
                node = Core.Query.Clone(nodeOverview.node);
                status = nodeOverview.status;
                loadLevel = nodeOverview.loadLevel;
                role = nodeOverview.role;
                isDefault = nodeOverview.isDefault;
                runningJobCount = nodeOverview.runningJobCount;
                reservedThreads = nodeOverview.reservedThreads;
                reservedMemoryMiB = nodeOverview.reservedMemoryMiB;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOverview"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeOverview(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the machine, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public Node? Node => Core.Query.Clone(node);

        /// <summary>
        /// Gets the status of the machine.
        /// </summary>
        [JsonIgnore]
        public NodeStatus Status => status;

        /// <summary>
        /// Gets the level of the processor use.
        /// </summary>
        [JsonIgnore]
        public NodeLoadLevel LoadLevel => loadLevel;

        /// <summary>
        /// Gets the role of the caller on the machine.
        /// </summary>
        [JsonIgnore]
        public NodeAccessRole Role => role;

        /// <summary>
        /// Gets a value indicating whether it is the default machine of the caller.
        /// </summary>
        [JsonIgnore]
        public bool IsDefault => isDefault;

        /// <summary>
        /// Gets the number of jobs the machine runs now: claimed, running or waiting for a cancellation. An interrupted job is not counted. Null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public int? RunningJobCount => runningJobCount;

        /// <summary>
        /// Gets the threads of the machine budget the jobs of <see cref="RunningJobCount"/> hold, from the server's record of the reservations (06 §3.2), or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public int? ReservedThreads => reservedThreads;

        /// <summary>
        /// Gets the memory of the machine budget the jobs of <see cref="RunningJobCount"/> hold in MiB, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public int? ReservedMemoryMiB => reservedMemoryMiB;
    }
}