using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What the tray lets all jobs of a machine use together.
    /// </summary>
    public class NodeBudget : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Threads))]
        private readonly int? threads;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int? memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(DiskGiB))]
        private readonly int? diskGiB;

        [JsonInclude, JsonPropertyName(nameof(MaxConcurrentJobs))]
        private readonly int? maxConcurrentJobs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBudget"/> class.
        /// </summary>
        /// <param name="threads">The number of threads.</param>
        /// <param name="memoryMiB">The memory in MiB.</param>
        /// <param name="diskGiB">The disk space in GiB.</param>
        /// <param name="maxConcurrentJobs">The highest number of jobs at once; 0 means as many as fit.</param>
        public NodeBudget(int? threads, int? memoryMiB, int? diskGiB, int? maxConcurrentJobs)
            : base()
        {
            this.threads = threads;
            this.memoryMiB = memoryMiB;
            this.diskGiB = diskGiB;
            this.maxConcurrentJobs = maxConcurrentJobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBudget"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeBudget">The instance to copy, or null for an empty instance.</param>
        public NodeBudget(NodeBudget? nodeBudget)
            : base(nodeBudget)
        {
            if (nodeBudget is not null)
            {
                threads = nodeBudget.threads;
                memoryMiB = nodeBudget.memoryMiB;
                diskGiB = nodeBudget.diskGiB;
                maxConcurrentJobs = nodeBudget.maxConcurrentJobs;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBudget"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeBudget(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of threads.
        /// </summary>
        [JsonIgnore]
        public int? Threads => threads;

        /// <summary>
        /// Gets the memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the disk space in GiB.
        /// </summary>
        [JsonIgnore]
        public int? DiskGiB => diskGiB;

        /// <summary>
        /// Gets the highest number of jobs at once; 0 means as many as fit.
        /// </summary>
        [JsonIgnore]
        public int? MaxConcurrentJobs => maxConcurrentJobs;
    }
}
