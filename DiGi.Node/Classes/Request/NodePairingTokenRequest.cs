using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The poll of a tray for the result of its pairing.
    /// </summary>
    public class NodePairingTokenRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(DeviceCode))]
        private readonly string? deviceCode;

        [JsonInclude, JsonPropertyName(nameof(Signature))]
        private readonly string? signature;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingTokenRequest"/> class.
        /// </summary>
        /// <param name="deviceCode">The secret device code of the pairing, or null when it is unknown.</param>
        /// <param name="signature">The signature of the pairing text by the key of the request, Base64, or null when it is unknown.</param>
        public NodePairingTokenRequest(string? deviceCode, string? signature)
            : base()
        {
            this.deviceCode = deviceCode;
            this.signature = signature;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingTokenRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePairingTokenRequest">The instance to copy, or null for an empty instance.</param>
        public NodePairingTokenRequest(NodePairingTokenRequest? nodePairingTokenRequest)
            : base(nodePairingTokenRequest)
        {
            if (nodePairingTokenRequest is not null)
            {
                deviceCode = nodePairingTokenRequest.deviceCode;
                signature = nodePairingTokenRequest.signature;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingTokenRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePairingTokenRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the secret device code of the pairing, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? DeviceCode => deviceCode;

        /// <summary>
        /// Gets the signature of the pairing text by the key of the request, Base64, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Signature => signature;
    }
}