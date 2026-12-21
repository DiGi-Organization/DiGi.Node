using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The request of an unpaired tray to start a pairing.
    /// </summary>
    public class NodePairingRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(OsVersion))]
        private readonly string? osVersion;

        [JsonInclude, JsonPropertyName(nameof(AppVersion))]
        private readonly string? appVersion;

        [JsonInclude, JsonPropertyName(nameof(Hardware))]
        private readonly NodeSpecification? hardware;

        [JsonInclude, JsonPropertyName(nameof(PublicKey))]
        private readonly string? publicKey;

        [JsonInclude, JsonPropertyName(nameof(KeyKind))]
        private readonly NodeKeyKind keyKind;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingRequest"/> class.
        /// </summary>
        /// <param name="machineName">The name of the computer, or null when it is unknown.</param>
        /// <param name="osVersion">The version of the operating system, or null when it is unknown.</param>
        /// <param name="appVersion">The version of the tray application, or null when it is unknown.</param>
        /// <param name="hardware">The specification of the machine, or null when it is unknown.</param>
        /// <param name="publicKey">The public key of the machine, Base64 SubjectPublicKeyInfo, or null when it is unknown.</param>
        /// <param name="keyKind">The place the key is kept, as reported.</param>
        public NodePairingRequest(string? machineName, string? osVersion, string? appVersion, NodeSpecification? hardware, string? publicKey, NodeKeyKind keyKind)
            : base()
        {
            this.machineName = machineName;
            this.osVersion = osVersion;
            this.appVersion = appVersion;
            this.hardware = Core.Query.Clone(hardware);
            this.publicKey = publicKey;
            this.keyKind = keyKind;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePairingRequest">The instance to copy, or null for an empty instance.</param>
        public NodePairingRequest(NodePairingRequest? nodePairingRequest)
            : base(nodePairingRequest)
        {
            if (nodePairingRequest is not null)
            {
                machineName = nodePairingRequest.machineName;
                osVersion = nodePairingRequest.osVersion;
                appVersion = nodePairingRequest.appVersion;
                hardware = Core.Query.Clone(nodePairingRequest.hardware);
                publicKey = nodePairingRequest.publicKey;
                keyKind = nodePairingRequest.keyKind;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePairingRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the computer, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the version of the operating system, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? OsVersion => osVersion;

        /// <summary>
        /// Gets the version of the tray application, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? AppVersion => appVersion;

        /// <summary>
        /// Gets the specification of the machine, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public NodeSpecification? Hardware => Core.Query.Clone(hardware);

        /// <summary>
        /// Gets the public key of the machine, Base64 SubjectPublicKeyInfo, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? PublicKey => publicKey;

        /// <summary>
        /// Gets the place the key is kept, as reported.
        /// </summary>
        [JsonIgnore]
        public NodeKeyKind KeyKind => keyKind;
    }
}