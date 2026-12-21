using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One account that was approved at the machine.
    /// </summary>
    public class NodeAccessApproval : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(AccessId))]
        private readonly Guid accessId;

        [JsonInclude, JsonPropertyName(nameof(AcceptedAt))]
        private readonly DateTimeOffset? acceptedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessApproval"/> class.
        /// </summary>
        /// <param name="accessId">The id of the access grant.</param>
        /// <param name="acceptedAt">The time the account accepted the grant, or null when it is unknown; an approval with another time is ignored.</param>
        public NodeAccessApproval(Guid accessId, DateTimeOffset? acceptedAt)
            : base()
        {
            this.accessId = accessId;
            this.acceptedAt = acceptedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessApproval"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAccessApproval">The instance to copy, or null for an empty instance.</param>
        public NodeAccessApproval(NodeAccessApproval? nodeAccessApproval)
            : base(nodeAccessApproval)
        {
            if (nodeAccessApproval is not null)
            {
                accessId = nodeAccessApproval.accessId;
                acceptedAt = nodeAccessApproval.acceptedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessApproval"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAccessApproval(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the access grant.
        /// </summary>
        [JsonIgnore]
        public Guid AccessId => accessId;

        /// <summary>
        /// Gets the time the account accepted the grant, or null when it is unknown; an approval with another time is ignored.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? AcceptedAt => acceptedAt;
    }
}