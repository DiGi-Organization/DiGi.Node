using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The progress of a running job; it renews the lease.
    /// </summary>
    public class NodeJobProgressRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(Seq))]
        private readonly int seq;

        [JsonInclude, JsonPropertyName(nameof(Current))]
        private readonly long? current;

        [JsonInclude, JsonPropertyName(nameof(Total))]
        private readonly long? total;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(LogLines))]
        private readonly List<string>? logLines;

        [JsonInclude, JsonPropertyName(nameof(CheckpointJson))]
        private readonly string? checkpointJson;

        [JsonInclude, JsonPropertyName(nameof(CheckpointSeq))]
        private readonly int checkpointSeq;

        [JsonInclude, JsonPropertyName(nameof(CpuPercent))]
        private readonly int? cpuPercent;

        [JsonInclude, JsonPropertyName(nameof(AvailableMemoryMiB))]
        private readonly int? availableMemoryMiB;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobProgressRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="seq">The number of the message; an older one is ignored.</param>
        /// <param name="current">The work done.</param>
        /// <param name="total">The work in total.</param>
        /// <param name="message">A short text about the progress.</param>
        /// <param name="logLines">New log lines.</param>
        /// <param name="checkpointJson">A checkpoint to resume from, or null.</param>
        /// <param name="checkpointSeq">The number of the checkpoint; an older one is ignored.</param>
        /// <param name="cpuPercent">The processor use of the whole machine in percent.</param>
        /// <param name="availableMemoryMiB">The free physical memory in MiB.</param>
        public NodeJobProgressRequest(
            Guid claimId,
            int seq,
            long? current,
            long? total,
            string? message,
            IEnumerable<string>? logLines,
            string? checkpointJson,
            int checkpointSeq,
            int? cpuPercent,
            int? availableMemoryMiB)
            : base()
        {
            this.claimId = claimId;
            this.seq = seq;
            this.current = current;
            this.total = total;
            this.message = message;
            this.logLines = logLines is null ? null : [.. logLines];
            this.checkpointJson = checkpointJson;
            this.checkpointSeq = checkpointSeq;
            this.cpuPercent = cpuPercent;
            this.availableMemoryMiB = availableMemoryMiB;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobProgressRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobProgressRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobProgressRequest(NodeJobProgressRequest? nodeJobProgressRequest)
            : base(nodeJobProgressRequest)
        {
            if (nodeJobProgressRequest is not null)
            {
                claimId = nodeJobProgressRequest.claimId;
                seq = nodeJobProgressRequest.seq;
                current = nodeJobProgressRequest.current;
                total = nodeJobProgressRequest.total;
                message = nodeJobProgressRequest.message;
                logLines = nodeJobProgressRequest.logLines is null ? null : [.. nodeJobProgressRequest.logLines];
                checkpointJson = nodeJobProgressRequest.checkpointJson;
                checkpointSeq = nodeJobProgressRequest.checkpointSeq;
                cpuPercent = nodeJobProgressRequest.cpuPercent;
                availableMemoryMiB = nodeJobProgressRequest.availableMemoryMiB;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobProgressRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobProgressRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets the number of the message; an older one is ignored.
        /// </summary>
        [JsonIgnore]
        public int Seq => seq;

        /// <summary>
        /// Gets the work done.
        /// </summary>
        [JsonIgnore]
        public long? Current => current;

        /// <summary>
        /// Gets the work in total.
        /// </summary>
        [JsonIgnore]
        public long? Total => total;

        /// <summary>
        /// Gets a short text about the progress.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets new log lines.
        /// </summary>
        [JsonIgnore]
        public List<string>? LogLines => logLines is null ? null : [.. logLines];

        /// <summary>
        /// Gets a checkpoint to resume from, or null.
        /// </summary>
        [JsonIgnore]
        public string? CheckpointJson => checkpointJson;

        /// <summary>
        /// Gets the number of the checkpoint; an older one is ignored.
        /// </summary>
        [JsonIgnore]
        public int CheckpointSeq => checkpointSeq;

        /// <summary>
        /// Gets the processor use of the whole machine in percent.
        /// </summary>
        [JsonIgnore]
        public int? CpuPercent => cpuPercent;

        /// <summary>
        /// Gets the free physical memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? AvailableMemoryMiB => availableMemoryMiB;
    }
}