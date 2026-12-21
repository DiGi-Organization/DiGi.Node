using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A token that only uploads the outputs of a job that finished after its lease ended.
    /// </summary>
    public class NodeJobDeliveryResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(DeliveryToken))]
        private readonly string? deliveryToken;

        [JsonInclude, JsonPropertyName(nameof(ExpiresIn))]
        private readonly int expiresIn;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobDeliveryResult"/> class.
        /// </summary>
        /// <param name="deliveryToken">The token.</param>
        /// <param name="expiresIn">The number of seconds it stays valid.</param>
        public NodeJobDeliveryResult(string? deliveryToken, int expiresIn)
            : base()
        {
            this.deliveryToken = deliveryToken;
            this.expiresIn = expiresIn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobDeliveryResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobDeliveryResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobDeliveryResult(NodeJobDeliveryResult? nodeJobDeliveryResult)
            : base(nodeJobDeliveryResult)
        {
            if (nodeJobDeliveryResult is not null)
            {
                deliveryToken = nodeJobDeliveryResult.deliveryToken;
                expiresIn = nodeJobDeliveryResult.expiresIn;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobDeliveryResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobDeliveryResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the token.
        /// </summary>
        [JsonIgnore]
        public string? DeliveryToken => deliveryToken;

        /// <summary>
        /// Gets the number of seconds it stays valid.
        /// </summary>
        [JsonIgnore]
        public int ExpiresIn => expiresIn;
    }
}