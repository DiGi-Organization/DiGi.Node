using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Reports that a job finished.
    /// </summary>
    public class NodeJobCompleteRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(ResultJson))]
        private readonly string? resultJson;

        [JsonInclude, JsonPropertyName(nameof(ActivityJson))]
        private readonly string? activityJson;

        [JsonInclude, JsonPropertyName(nameof(Measures))]
        private readonly NodeJobMeasures? measures;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCompleteRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="resultJson">The result of the job, or null when the job produced none.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null when it is unknown.</param>
        /// <param name="measures">What the job really used, or null when it is unknown.</param>
        public NodeJobCompleteRequest(Guid claimId, string? resultJson, string? activityJson, NodeJobMeasures? measures)
            : base()
        {
            this.claimId = claimId;
            this.resultJson = resultJson;
            this.activityJson = activityJson;
            this.measures = Core.Query.Clone(measures);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCompleteRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobCompleteRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobCompleteRequest(NodeJobCompleteRequest? nodeJobCompleteRequest)
            : base(nodeJobCompleteRequest)
        {
            if (nodeJobCompleteRequest is not null)
            {
                claimId = nodeJobCompleteRequest.claimId;
                resultJson = nodeJobCompleteRequest.resultJson;
                activityJson = nodeJobCompleteRequest.activityJson;
                measures = Core.Query.Clone(nodeJobCompleteRequest.measures);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCompleteRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobCompleteRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets the result of the job, or null when the job produced none.
        /// </summary>
        [JsonIgnore]
        public string? ResultJson => resultJson;

        /// <summary>
        /// Gets what the job read and wrote through the broker, or null when it is unknown.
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