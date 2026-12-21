using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A job a machine holds, named in its heartbeat.
    /// </summary>
    public class NodeHeldJob : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeldJob"/> class.
        /// </summary>
        /// <param name="jobId">The id of the job.</param>
        /// <param name="claimId">The id of the claim.</param>
        public NodeHeldJob(Guid jobId, Guid claimId)
            : base()
        {
            this.jobId = jobId;
            this.claimId = claimId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeldJob"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeHeldJob">The instance to copy, or null for an empty instance.</param>
        public NodeHeldJob(NodeHeldJob? nodeHeldJob)
            : base(nodeHeldJob)
        {
            if (nodeHeldJob is not null)
            {
                jobId = nodeHeldJob.jobId;
                claimId = nodeHeldJob.claimId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeldJob"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeHeldJob(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the job.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;
    }
}