using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The state of a job after a transition, also answered when the transition is repeated.
    /// </summary>
    public class NodeJobStateResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeJobStatus status;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobStateResult"/> class.
        /// </summary>
        /// <param name="jobId">The id of the job.</param>
        /// <param name="status">The status of the job.</param>
        /// <param name="reason">The reason of the status.</param>
        public NodeJobStateResult(Guid jobId, NodeJobStatus status, NodeJobReason reason)
            : base()
        {
            this.jobId = jobId;
            this.status = status;
            this.reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobStateResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobStateResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobStateResult(NodeJobStateResult? nodeJobStateResult)
            : base(nodeJobStateResult)
        {
            if (nodeJobStateResult is not null)
            {
                jobId = nodeJobStateResult.jobId;
                status = nodeJobStateResult.status;
                reason = nodeJobStateResult.reason;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobStateResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobStateResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the job.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the status of the job.
        /// </summary>
        [JsonIgnore]
        public NodeJobStatus Status => status;

        /// <summary>
        /// Gets the reason of the status.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;
    }
}