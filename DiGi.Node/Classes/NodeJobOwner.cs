using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The account a claimed job belongs to.
    /// </summary>
    public class NodeJobOwner : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(IsNodeOwner))]
        private readonly bool isNodeOwner;

        [JsonInclude, JsonPropertyName(nameof(MaskedEmail))]
        private readonly string? maskedEmail;

        [JsonInclude, JsonPropertyName(nameof(AccessId))]
        private readonly Guid? accessId;

        [JsonInclude, JsonPropertyName(nameof(AcceptedAt))]
        private readonly DateTimeOffset? acceptedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobOwner"/> class.
        /// </summary>
        /// <param name="isNodeOwner">The answer whether the account owns the machine.</param>
        /// <param name="maskedEmail">The masked e-mail address of the account, or null when it is unknown.</param>
        /// <param name="accessId">The id of its access grant, or null when it is unknown.</param>
        /// <param name="acceptedAt">The time it accepted the grant, or null when it is unknown.</param>
        public NodeJobOwner(bool isNodeOwner, string? maskedEmail, Guid? accessId, DateTimeOffset? acceptedAt)
            : base()
        {
            this.isNodeOwner = isNodeOwner;
            this.maskedEmail = maskedEmail;
            this.accessId = accessId;
            this.acceptedAt = acceptedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobOwner"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobOwner">The instance to copy, or null for an empty instance.</param>
        public NodeJobOwner(NodeJobOwner? nodeJobOwner)
            : base(nodeJobOwner)
        {
            if (nodeJobOwner is not null)
            {
                isNodeOwner = nodeJobOwner.isNodeOwner;
                maskedEmail = nodeJobOwner.maskedEmail;
                accessId = nodeJobOwner.accessId;
                acceptedAt = nodeJobOwner.acceptedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobOwner"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobOwner(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether the account owns the machine.
        /// </summary>
        [JsonIgnore]
        public bool IsNodeOwner => isNodeOwner;

        /// <summary>
        /// Gets the masked e-mail address of the account, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? MaskedEmail => maskedEmail;

        /// <summary>
        /// Gets the id of its access grant, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public Guid? AccessId => accessId;

        /// <summary>
        /// Gets the time it accepted the grant, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? AcceptedAt => acceptedAt;
    }
}