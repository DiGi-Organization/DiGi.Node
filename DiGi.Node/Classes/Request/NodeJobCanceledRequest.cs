using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Acknowledges a cancellation, or reports one made at the machine.
    /// </summary>
    public class NodeJobCanceledRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(ActivityJson))]
        private readonly string? activityJson;

        [JsonInclude, JsonPropertyName(nameof(Measures))]
        private readonly NodeJobMeasures? measures;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCanceledRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="reason">Why the job ended.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null.</param>
        /// <param name="measures">What the job really used, or null.</param>
        public NodeJobCanceledRequest(Guid claimId, NodeJobReason reason, string? activityJson, NodeJobMeasures? measures)
            : base()
        {
            this.claimId = claimId;
            this.reason = reason;
            this.activityJson = activityJson;
            this.measures = Core.Query.Clone(measures);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCanceledRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobCanceledRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobCanceledRequest(NodeJobCanceledRequest? nodeJobCanceledRequest)
            : base(nodeJobCanceledRequest)
        {
            if (nodeJobCanceledRequest is not null)
            {
                claimId = nodeJobCanceledRequest.claimId;
                reason = nodeJobCanceledRequest.reason;
                activityJson = nodeJobCanceledRequest.activityJson;
                measures = Core.Query.Clone(nodeJobCanceledRequest.measures);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCanceledRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobCanceledRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets why the job ended.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets what the job read and wrote through the broker, or null.
        /// </summary>
        [JsonIgnore]
        public string? ActivityJson => activityJson;

        /// <summary>
        /// Gets what the job really used, or null.
        /// </summary>
        [JsonIgnore]
        public NodeJobMeasures? Measures => Core.Query.Clone(measures);
    }
}