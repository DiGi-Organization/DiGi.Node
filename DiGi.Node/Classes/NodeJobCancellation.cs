using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A job a machine must stop.
    /// </summary>
    public class NodeJobCancellation : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCancellation"/> class.
        /// </summary>
        /// <param name="jobId">The id of the job.</param>
        /// <param name="reason">Why the job must be stopped; a job stopped by the operator is ended without a grace period.</param>
        public NodeJobCancellation(Guid jobId, NodeJobReason reason)
            : base()
        {
            this.jobId = jobId;
            this.reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCancellation"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobCancellation">The instance to copy, or null for an empty instance.</param>
        public NodeJobCancellation(NodeJobCancellation? nodeJobCancellation)
            : base(nodeJobCancellation)
        {
            if (nodeJobCancellation is not null)
            {
                jobId = nodeJobCancellation.jobId;
                reason = nodeJobCancellation.reason;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCancellation"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobCancellation(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the job.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets why the job must be stopped; a job stopped by the operator is ended without a grace period.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;
    }
}