using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Takes an interrupted job back.
    /// </summary>
    public class NodeJobResumeRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(WorkerAlive))]
        private readonly bool workerAlive;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobResumeRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="workerAlive">The answer whether the worker process still runs.</param>
        public NodeJobResumeRequest(Guid claimId, bool workerAlive)
            : base()
        {
            this.claimId = claimId;
            this.workerAlive = workerAlive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobResumeRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobResumeRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobResumeRequest(NodeJobResumeRequest? nodeJobResumeRequest)
            : base(nodeJobResumeRequest)
        {
            if (nodeJobResumeRequest is not null)
            {
                claimId = nodeJobResumeRequest.claimId;
                workerAlive = nodeJobResumeRequest.workerAlive;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobResumeRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobResumeRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets the answer whether the worker process still runs.
        /// </summary>
        [JsonIgnore]
        public bool WorkerAlive => workerAlive;
    }
}