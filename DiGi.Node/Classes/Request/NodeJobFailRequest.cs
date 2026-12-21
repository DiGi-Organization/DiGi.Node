using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Reports that a job failed.
    /// </summary>
    public class NodeJobFailRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(ErrorType))]
        private readonly string? errorType;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(Details))]
        private readonly string? details;

        [JsonInclude, JsonPropertyName(nameof(ActivityJson))]
        private readonly string? activityJson;

        [JsonInclude, JsonPropertyName(nameof(Measures))]
        private readonly NodeJobMeasures? measures;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobFailRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="reason">Why the job failed.</param>
        /// <param name="errorType">The type of the error, or null when it is unknown.</param>
        /// <param name="message">The message of the error, or null when it is unknown.</param>
        /// <param name="details">Further details of the error, or null when it is unknown.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null.</param>
        /// <param name="measures">What the job really used, or null when it is unknown.</param>
        public NodeJobFailRequest(Guid claimId, NodeJobReason reason, string? errorType, string? message, string? details, string? activityJson, NodeJobMeasures? measures)
            : base()
        {
            this.claimId = claimId;
            this.reason = reason;
            this.errorType = errorType;
            this.message = message;
            this.details = details;
            this.activityJson = activityJson;
            this.measures = Core.Query.Clone(measures);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobFailRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobFailRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobFailRequest(NodeJobFailRequest? nodeJobFailRequest)
            : base(nodeJobFailRequest)
        {
            if (nodeJobFailRequest is not null)
            {
                claimId = nodeJobFailRequest.claimId;
                reason = nodeJobFailRequest.reason;
                errorType = nodeJobFailRequest.errorType;
                message = nodeJobFailRequest.message;
                details = nodeJobFailRequest.details;
                activityJson = nodeJobFailRequest.activityJson;
                measures = Core.Query.Clone(nodeJobFailRequest.measures);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobFailRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobFailRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets why the job failed.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the type of the error, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? ErrorType => errorType;

        /// <summary>
        /// Gets the message of the error, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets further details of the error, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Details => details;

        /// <summary>
        /// Gets what the job read and wrote through the broker, or null.
        /// </summary>
        [JsonIgnore]
        public string? ActivityJson => activityJson;

        /// <summary>
        /// Gets what the job really used, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public NodeJobMeasures? Measures => Core.Query.Clone(measures);
    }
}