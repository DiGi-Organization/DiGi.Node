using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Hands a job back before the machine shuts down, sleeps, exits or updates.
    /// </summary>
    public class NodeJobAbandonRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(WorkerAlive))]
        private readonly bool workerAlive;

        [JsonInclude, JsonPropertyName(nameof(Measures))]
        private readonly NodeJobMeasures? measures;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobAbandonRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="reason">Why the job is handed back.</param>
        /// <param name="workerAlive">The answer whether the worker process still runs.</param>
        /// <param name="measures">What the job really used, or null when it is unknown.</param>
        public NodeJobAbandonRequest(Guid claimId, NodeJobReason reason, bool workerAlive, NodeJobMeasures? measures)
            : base()
        {
            this.claimId = claimId;
            this.reason = reason;
            this.workerAlive = workerAlive;
            this.measures = Core.Query.Clone(measures);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobAbandonRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobAbandonRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobAbandonRequest(NodeJobAbandonRequest? nodeJobAbandonRequest)
            : base(nodeJobAbandonRequest)
        {
            if (nodeJobAbandonRequest is not null)
            {
                claimId = nodeJobAbandonRequest.claimId;
                reason = nodeJobAbandonRequest.reason;
                workerAlive = nodeJobAbandonRequest.workerAlive;
                measures = Core.Query.Clone(nodeJobAbandonRequest.measures);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobAbandonRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobAbandonRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets why the job is handed back.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the answer whether the worker process still runs.
        /// </summary>
        [JsonIgnore]
        public bool WorkerAlive => workerAlive;

        /// <summary>
        /// Gets what the job really used, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public NodeJobMeasures? Measures => Core.Query.Clone(measures);
    }
}