using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Replaces the consent given at a machine, signed by its key.
    /// </summary>
    public class NodeConsentRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Consent))]
        private readonly string? consent;

        [JsonInclude, JsonPropertyName(nameof(Challenge))]
        private readonly string? challenge;

        [JsonInclude, JsonPropertyName(nameof(Signature))]
        private readonly string? signature;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConsentRequest"/> class.
        /// </summary>
        /// <param name="consent">The JSON text of a <see cref="NodeConsent"/> exactly as signed, or null when it is unknown.</param>
        /// <param name="challenge">The challenge of the server, or null when it is unknown.</param>
        /// <param name="signature">The signature of the consent text, Base64, or null when it is unknown.</param>
        public NodeConsentRequest(string? consent, string? challenge, string? signature)
            : base()
        {
            this.consent = consent;
            this.challenge = challenge;
            this.signature = signature;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConsentRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeConsentRequest">The instance to copy, or null for an empty instance.</param>
        public NodeConsentRequest(NodeConsentRequest? nodeConsentRequest)
            : base(nodeConsentRequest)
        {
            if (nodeConsentRequest is not null)
            {
                consent = nodeConsentRequest.consent;
                challenge = nodeConsentRequest.challenge;
                signature = nodeConsentRequest.signature;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConsentRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeConsentRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the JSON text of a <see cref="NodeConsent"/> exactly as signed, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Consent => consent;

        /// <summary>
        /// Gets the challenge of the server, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Challenge => challenge;

        /// <summary>
        /// Gets the signature of the consent text, Base64, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Signature => signature;
    }
}