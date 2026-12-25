using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a run is expected to need (25 §3.2, D127): the amount of work, and the time as a range from the caller's own finished jobs. It promises nothing.
    /// </summary>
    public class NodeRunEstimate : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ElementCount))]
        private readonly int? elementCount;

        [JsonInclude, JsonPropertyName(nameof(UnitCount))]
        private readonly long? unitCount;

        [JsonInclude, JsonPropertyName(nameof(MinimumSeconds))]
        private readonly long? minimumSeconds;

        [JsonInclude, JsonPropertyName(nameof(MaximumSeconds))]
        private readonly long? maximumSeconds;

        [JsonInclude, JsonPropertyName(nameof(MachineCount))]
        private readonly int machineCount;

        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(MeasureCount))]
        private readonly int measureCount;

        [JsonInclude, JsonPropertyName(nameof(DownloadBytes))]
        private readonly long? downloadBytes;

        [JsonInclude, JsonPropertyName(nameof(UploadBytes))]
        private readonly long? uploadBytes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunEstimate"/> class.
        /// </summary>
        /// <param name="elementCount">The jobs or elements of the machines' steps, or null when they cannot be counted.</param>
        /// <param name="unitCount">The work in the steps' own unit, for example buildings, or null when it is not counted.</param>
        /// <param name="minimumSeconds">The lower end of the range in seconds, or null without an estimate.</param>
        /// <param name="maximumSeconds">The upper end of the range in seconds, or null without an estimate.</param>
        /// <param name="machineCount">The free machines the time is shared by.</param>
        /// <param name="machineName">The name of the machine when there is exactly one, or null.</param>
        /// <param name="measureCount">The finished jobs of the caller the time comes from.</param>
        /// <param name="downloadBytes">The expected bytes the machines receive, or null when unknown.</param>
        /// <param name="uploadBytes">The expected bytes the machines send, or null when unknown.</param>
        public NodeRunEstimate(
            int? elementCount,
            long? unitCount,
            long? minimumSeconds,
            long? maximumSeconds,
            int machineCount,
            string? machineName,
            int measureCount,
            long? downloadBytes,
            long? uploadBytes)
            : base()
        {
            this.elementCount = elementCount;
            this.unitCount = unitCount;
            this.minimumSeconds = minimumSeconds;
            this.maximumSeconds = maximumSeconds;
            this.machineCount = machineCount;
            this.machineName = machineName;
            this.measureCount = measureCount;
            this.downloadBytes = downloadBytes;
            this.uploadBytes = uploadBytes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunEstimate"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunEstimate">The instance to copy, or null for an empty instance.</param>
        public NodeRunEstimate(NodeRunEstimate? nodeRunEstimate)
            : base(nodeRunEstimate)
        {
            if (nodeRunEstimate is not null)
            {
                elementCount = nodeRunEstimate.elementCount;
                unitCount = nodeRunEstimate.unitCount;
                minimumSeconds = nodeRunEstimate.minimumSeconds;
                maximumSeconds = nodeRunEstimate.maximumSeconds;
                machineCount = nodeRunEstimate.machineCount;
                machineName = nodeRunEstimate.machineName;
                measureCount = nodeRunEstimate.measureCount;
                downloadBytes = nodeRunEstimate.downloadBytes;
                uploadBytes = nodeRunEstimate.uploadBytes;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunEstimate"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunEstimate(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the jobs or elements of the machines' steps, or null when they cannot be counted.
        /// </summary>
        [JsonIgnore]
        public int? ElementCount => elementCount;

        /// <summary>
        /// Gets the work in the steps' own unit, or null when it is not counted.
        /// </summary>
        [JsonIgnore]
        public long? UnitCount => unitCount;

        /// <summary>
        /// Gets the lower end of the range in seconds, or null without an estimate.
        /// </summary>
        [JsonIgnore]
        public long? MinimumSeconds => minimumSeconds;

        /// <summary>
        /// Gets the upper end of the range in seconds, or null without an estimate.
        /// </summary>
        [JsonIgnore]
        public long? MaximumSeconds => maximumSeconds;

        /// <summary>
        /// Gets the free machines the time is shared by.
        /// </summary>
        [JsonIgnore]
        public int MachineCount => machineCount;

        /// <summary>
        /// Gets the name of the machine when there is exactly one, or null.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the finished jobs of the caller the time comes from.
        /// </summary>
        [JsonIgnore]
        public int MeasureCount => measureCount;

        /// <summary>
        /// Gets the expected bytes the machines receive, or null when unknown.
        /// </summary>
        [JsonIgnore]
        public long? DownloadBytes => downloadBytes;

        /// <summary>
        /// Gets the expected bytes the machines send, or null when unknown.
        /// </summary>
        [JsonIgnore]
        public long? UploadBytes => uploadBytes;
    }
}
