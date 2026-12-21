using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The body of a request about a claimed job that carries nothing but the claim.
    /// </summary>
    public class NodeJobRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobRequest"/> class.
        /// </summary>
        /// <param name="claimId">The id of the claim.</param>
        public NodeJobRequest(Guid claimId)
            : base()
        {
            this.claimId = claimId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobRequest(NodeJobRequest? nodeJobRequest)
            : base(nodeJobRequest)
        {
            if (nodeJobRequest is not null)
            {
                claimId = nodeJobRequest.claimId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;
    }
}