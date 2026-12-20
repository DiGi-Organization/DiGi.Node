using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What one claim of a job really used. The tray sends it once, when the claim ends. Every unknown value is null, never 0.
    /// </summary>
    public class NodeJobMeasures : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(PeakMemoryMiB))]
        private readonly int? peakMemoryMiB;

        [JsonInclude, JsonPropertyName(nameof(CpuSeconds))]
        private readonly double? cpuSeconds;

        [JsonInclude, JsonPropertyName(nameof(RunSeconds))]
        private readonly double? runSeconds;

        [JsonInclude, JsonPropertyName(nameof(InputBytes))]
        private readonly long? inputBytes;

        [JsonInclude, JsonPropertyName(nameof(OutputBytes))]
        private readonly long? outputBytes;

        [JsonInclude, JsonPropertyName(nameof(GrantedThreads))]
        private readonly int? grantedThreads;

        [JsonInclude, JsonPropertyName(nameof(SpeedSingle))]
        private readonly int? speedSingle;

        [JsonInclude, JsonPropertyName(nameof(Units))]
        private readonly long? units;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobMeasures"/> class.
        /// </summary>
        /// <param name="peakMemoryMiB">The highest memory of all processes of the job in MiB.</param>
        /// <param name="cpuSeconds">The processor time of all processes in seconds.</param>
        /// <param name="runSeconds">The time from the start to the end of the worker in seconds, without time asleep or offline.</param>
        /// <param name="inputBytes">The number of bytes really received; an input from the cache counts 0.</param>
        /// <param name="outputBytes">The number of bytes really sent.</param>
        /// <param name="grantedThreads">The number of threads granted to the job.</param>
        /// <param name="speedSingle">The single-thread score of the machine at that time.</param>
        /// <param name="units">The number of units of work done.</param>
        public NodeJobMeasures(
            int? peakMemoryMiB,
            double? cpuSeconds,
            double? runSeconds,
            long? inputBytes,
            long? outputBytes,
            int? grantedThreads,
            int? speedSingle,
            long? units)
            : base()
        {
            this.peakMemoryMiB = peakMemoryMiB;
            this.cpuSeconds = cpuSeconds;
            this.runSeconds = runSeconds;
            this.inputBytes = inputBytes;
            this.outputBytes = outputBytes;
            this.grantedThreads = grantedThreads;
            this.speedSingle = speedSingle;
            this.units = units;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobMeasures"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobMeasures">The instance to copy, or null for an empty instance.</param>
        public NodeJobMeasures(NodeJobMeasures? nodeJobMeasures)
            : base(nodeJobMeasures)
        {
            if (nodeJobMeasures is not null)
            {
                peakMemoryMiB = nodeJobMeasures.peakMemoryMiB;
                cpuSeconds = nodeJobMeasures.cpuSeconds;
                runSeconds = nodeJobMeasures.runSeconds;
                inputBytes = nodeJobMeasures.inputBytes;
                outputBytes = nodeJobMeasures.outputBytes;
                grantedThreads = nodeJobMeasures.grantedThreads;
                speedSingle = nodeJobMeasures.speedSingle;
                units = nodeJobMeasures.units;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobMeasures"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobMeasures(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the highest memory of all processes of the job in MiB.
        /// </summary>
        [JsonIgnore]
        public int? PeakMemoryMiB => peakMemoryMiB;

        /// <summary>
        /// Gets the processor time of all processes in seconds.
        /// </summary>
        [JsonIgnore]
        public double? CpuSeconds => cpuSeconds;

        /// <summary>
        /// Gets the time from the start to the end of the worker in seconds, without time asleep or offline.
        /// </summary>
        [JsonIgnore]
        public double? RunSeconds => runSeconds;

        /// <summary>
        /// Gets the number of bytes really received; an input from the cache counts 0.
        /// </summary>
        [JsonIgnore]
        public long? InputBytes => inputBytes;

        /// <summary>
        /// Gets the number of bytes really sent.
        /// </summary>
        [JsonIgnore]
        public long? OutputBytes => outputBytes;

        /// <summary>
        /// Gets the number of threads granted to the job.
        /// </summary>
        [JsonIgnore]
        public int? GrantedThreads => grantedThreads;

        /// <summary>
        /// Gets the single-thread score of the machine at that time.
        /// </summary>
        [JsonIgnore]
        public int? SpeedSingle => speedSingle;

        /// <summary>
        /// Gets the number of units of work done.
        /// </summary>
        [JsonIgnore]
        public long? Units => units;
    }
}
