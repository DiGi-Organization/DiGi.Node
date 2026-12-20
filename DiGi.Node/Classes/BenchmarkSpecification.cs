using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The result of the benchmark package on a machine. Only scores of the same version are comparable.
    /// </summary>
    public class BenchmarkSpecification : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(SingleThread))]
        private readonly int? singleThread;

        [JsonInclude, JsonPropertyName(nameof(MultiThread))]
        private readonly int? multiThread;

        [JsonInclude, JsonPropertyName(nameof(Threads))]
        private readonly int? threads;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly int? version;

        [JsonInclude, JsonPropertyName(nameof(MeasuredAt))]
        private readonly DateTimeOffset? measuredAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="BenchmarkSpecification"/> class.
        /// </summary>
        /// <param name="singleThread">The score on one thread.</param>
        /// <param name="multiThread">The score on as many threads as jobs may use.</param>
        /// <param name="threads">The number of threads the multi-thread score was measured on.</param>
        /// <param name="version">The version of the scale.</param>
        /// <param name="measuredAt">The time of the measurement.</param>
        public BenchmarkSpecification(int? singleThread, int? multiThread, int? threads, int? version, DateTimeOffset? measuredAt)
            : base()
        {
            this.singleThread = singleThread;
            this.multiThread = multiThread;
            this.threads = threads;
            this.version = version;
            this.measuredAt = measuredAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BenchmarkSpecification"/> class as a copy of another instance.
        /// </summary>
        /// <param name="benchmarkSpecification">The instance to copy, or null for an empty instance.</param>
        public BenchmarkSpecification(BenchmarkSpecification? benchmarkSpecification)
            : base(benchmarkSpecification)
        {
            if (benchmarkSpecification is not null)
            {
                singleThread = benchmarkSpecification.singleThread;
                multiThread = benchmarkSpecification.multiThread;
                threads = benchmarkSpecification.threads;
                version = benchmarkSpecification.version;
                measuredAt = benchmarkSpecification.measuredAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BenchmarkSpecification"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public BenchmarkSpecification(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the score on one thread.
        /// </summary>
        [JsonIgnore]
        public int? SingleThread => singleThread;

        /// <summary>
        /// Gets the score on as many threads as jobs may use.
        /// </summary>
        [JsonIgnore]
        public int? MultiThread => multiThread;

        /// <summary>
        /// Gets the number of threads the multi-thread score was measured on.
        /// </summary>
        [JsonIgnore]
        public int? Threads => threads;

        /// <summary>
        /// Gets the version of the scale.
        /// </summary>
        [JsonIgnore]
        public int? Version => version;

        /// <summary>
        /// Gets the time of the measurement.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? MeasuredAt => measuredAt;
    }
}
