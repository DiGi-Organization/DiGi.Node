using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer to a progress message.
    /// </summary>
    public class NodeJobProgressResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Cancel))]
        private readonly bool cancel;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(LeaseSeconds))]
        private readonly int leaseSeconds;

        [JsonInclude, JsonPropertyName(nameof(JobToken))]
        private readonly string? jobToken;

        [JsonInclude, JsonPropertyName(nameof(JobTokenExpiresAt))]
        private readonly DateTimeOffset? jobTokenExpiresAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobProgressResult"/> class.
        /// </summary>
        /// <param name="cancel">The answer whether the machine must stop the job.</param>
        /// <param name="reason">Why it must stop.</param>
        /// <param name="leaseSeconds">The number of seconds the lease now lasts.</param>
        /// <param name="jobToken">A renewed job token, or null.</param>
        /// <param name="jobTokenExpiresAt">The time the token expires.</param>
        public NodeJobProgressResult(bool cancel, NodeJobReason reason, int leaseSeconds, string? jobToken, DateTimeOffset? jobTokenExpiresAt)
            : base()
        {
            this.cancel = cancel;
            this.reason = reason;
            this.leaseSeconds = leaseSeconds;
            this.jobToken = jobToken;
            this.jobTokenExpiresAt = jobTokenExpiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobProgressResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobProgressResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobProgressResult(NodeJobProgressResult? nodeJobProgressResult)
            : base(nodeJobProgressResult)
        {
            if (nodeJobProgressResult is not null)
            {
                cancel = nodeJobProgressResult.cancel;
                reason = nodeJobProgressResult.reason;
                leaseSeconds = nodeJobProgressResult.leaseSeconds;
                jobToken = nodeJobProgressResult.jobToken;
                jobTokenExpiresAt = nodeJobProgressResult.jobTokenExpiresAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobProgressResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobProgressResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether the machine must stop the job.
        /// </summary>
        [JsonIgnore]
        public bool Cancel => cancel;

        /// <summary>
        /// Gets why it must stop.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the number of seconds the lease now lasts.
        /// </summary>
        [JsonIgnore]
        public int LeaseSeconds => leaseSeconds;

        /// <summary>
        /// Gets a renewed job token, or null.
        /// </summary>
        [JsonIgnore]
        public string? JobToken => jobToken;

        /// <summary>
        /// Gets the time the token expires.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? JobTokenExpiresAt => jobTokenExpiresAt;
    }
}