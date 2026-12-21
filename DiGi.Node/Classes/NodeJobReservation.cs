using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a claimed job reserves of the machine budget.
    /// </summary>
    public class NodeJobReservation : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Threads))]
        private readonly int threads;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(DiskGiB))]
        private readonly int diskGiB;

        [JsonInclude, JsonPropertyName(nameof(Processes))]
        private readonly int processes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobReservation"/> class.
        /// </summary>
        /// <param name="threads">The number of threads.</param>
        /// <param name="memoryMiB">The memory in MiB.</param>
        /// <param name="diskGiB">The disk space in GiB.</param>
        /// <param name="processes">The number of processes.</param>
        public NodeJobReservation(int threads, int memoryMiB, int diskGiB, int processes)
            : base()
        {
            this.threads = threads;
            this.memoryMiB = memoryMiB;
            this.diskGiB = diskGiB;
            this.processes = processes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobReservation"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobReservation">The instance to copy, or null for an empty instance.</param>
        public NodeJobReservation(NodeJobReservation? nodeJobReservation)
            : base(nodeJobReservation)
        {
            if (nodeJobReservation is not null)
            {
                threads = nodeJobReservation.threads;
                memoryMiB = nodeJobReservation.memoryMiB;
                diskGiB = nodeJobReservation.diskGiB;
                processes = nodeJobReservation.processes;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobReservation"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobReservation(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of threads.
        /// </summary>
        [JsonIgnore]
        public int Threads => threads;

        /// <summary>
        /// Gets the memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the disk space in GiB.
        /// </summary>
        [JsonIgnore]
        public int DiskGiB => diskGiB;

        /// <summary>
        /// Gets the number of processes.
        /// </summary>
        [JsonIgnore]
        public int Processes => processes;
    }
}