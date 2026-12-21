using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The new lease of a resumed job.
    /// </summary>
    public class NodeJobResumeResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(LeaseSeconds))]
        private readonly int leaseSeconds;

        [JsonInclude, JsonPropertyName(nameof(JobToken))]
        private readonly string? jobToken;

        [JsonInclude, JsonPropertyName(nameof(JobTokenExpiresAt))]
        private readonly DateTimeOffset? jobTokenExpiresAt;

        [JsonInclude, JsonPropertyName(nameof(CheckpointJson))]
        private readonly string? checkpointJson;

        [JsonInclude, JsonPropertyName(nameof(CheckpointSeq))]
        private readonly int checkpointSeq;

        [JsonInclude, JsonPropertyName(nameof(Attempt))]
        private readonly int attempt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobResumeResult"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim, a new one when the worker was gone.</param>
        /// <param name="leaseSeconds">The number of seconds the lease lasts.</param>
        /// <param name="jobToken">The token of the job, or null.</param>
        /// <param name="jobTokenExpiresAt">The time the token expires, or null.</param>
        /// <param name="checkpointJson">The checkpoint to start from, or null.</param>
        /// <param name="checkpointSeq">The number of the checkpoint.</param>
        /// <param name="attempt">The number of this attempt.</param>
        public NodeJobResumeResult(Guid claimId, int leaseSeconds, string? jobToken, DateTimeOffset? jobTokenExpiresAt, string? checkpointJson, int checkpointSeq, int attempt)
            : base()
        {
            this.claimId = claimId;
            this.leaseSeconds = leaseSeconds;
            this.jobToken = jobToken;
            this.jobTokenExpiresAt = jobTokenExpiresAt;
            this.checkpointJson = checkpointJson;
            this.checkpointSeq = checkpointSeq;
            this.attempt = attempt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobResumeResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobResumeResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobResumeResult(NodeJobResumeResult? nodeJobResumeResult)
            : base(nodeJobResumeResult)
        {
            if (nodeJobResumeResult is not null)
            {
                claimId = nodeJobResumeResult.claimId;
                leaseSeconds = nodeJobResumeResult.leaseSeconds;
                jobToken = nodeJobResumeResult.jobToken;
                jobTokenExpiresAt = nodeJobResumeResult.jobTokenExpiresAt;
                checkpointJson = nodeJobResumeResult.checkpointJson;
                checkpointSeq = nodeJobResumeResult.checkpointSeq;
                attempt = nodeJobResumeResult.attempt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobResumeResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobResumeResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim, a new one when the worker was gone.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets the number of seconds the lease lasts.
        /// </summary>
        [JsonIgnore]
        public int LeaseSeconds => leaseSeconds;

        /// <summary>
        /// Gets the token of the job, or null.
        /// </summary>
        [JsonIgnore]
        public string? JobToken => jobToken;

        /// <summary>
        /// Gets the time the token expires, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? JobTokenExpiresAt => jobTokenExpiresAt;

        /// <summary>
        /// Gets the checkpoint to start from, or null.
        /// </summary>
        [JsonIgnore]
        public string? CheckpointJson => checkpointJson;

        /// <summary>
        /// Gets the number of the checkpoint.
        /// </summary>
        [JsonIgnore]
        public int CheckpointSeq => checkpointSeq;

        /// <summary>
        /// Gets the number of this attempt.
        /// </summary>
        [JsonIgnore]
        public int Attempt => attempt;
    }
}