using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One pairing in progress, the node.pairing table row: the hash of the secret device code that identifies it, the codes traded with the user, and the machine created for it.
    /// </summary>
    public class NodePairing : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(DeviceCodeHash))]
        private readonly string? deviceCodeHash;

        [JsonInclude, JsonPropertyName(nameof(UserCode))]
        private readonly string? userCode;

        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(OsVersion))]
        private readonly string? osVersion;

        [JsonInclude, JsonPropertyName(nameof(AppVersion))]
        private readonly string? appVersion;

        [JsonInclude, JsonPropertyName(nameof(Hardware))]
        private readonly NodeSpecification? hardware;

        [JsonInclude, JsonPropertyName(nameof(RequestIpCountry))]
        private readonly string? requestIpCountry;

        [JsonInclude, JsonPropertyName(nameof(PublicKey))]
        private readonly string? publicKey;

        [JsonInclude, JsonPropertyName(nameof(KeyKind))]
        private readonly NodeKeyKind keyKind;

        [JsonInclude, JsonPropertyName(nameof(ExpiresAt))]
        private readonly DateTimeOffset? expiresAt;

        [JsonInclude, JsonPropertyName(nameof(ApprovedUserId))]
        private readonly int? approvedUserId;

        [JsonInclude, JsonPropertyName(nameof(ApprovedEmail))]
        private readonly string? approvedEmail;

        [JsonInclude, JsonPropertyName(nameof(ApprovedName))]
        private readonly string? approvedName;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(TokenIssuedAt))]
        private readonly DateTimeOffset? tokenIssuedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairing"/> class.
        /// </summary>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="userCode">The eight characters shown in the tray and typed by the user.</param>
        /// <param name="machineName">The name of the computer as the tray reported it.</param>
        /// <param name="osVersion">The version of the operating system as reported, or null.</param>
        /// <param name="appVersion">The version of the tray application as reported, or null.</param>
        /// <param name="hardware">The specification of the machine as reported, or null.</param>
        /// <param name="requestIpCountry">The country of the requesting address, or null.</param>
        /// <param name="publicKey">The public key of the machine, Base64 SubjectPublicKeyInfo.</param>
        /// <param name="keyKind">The place the key is kept, as reported.</param>
        /// <param name="expiresAt">When the codes stop being valid.</param>
        /// <param name="approvedUserId">The account that approved the pairing, or null while it waits.</param>
        /// <param name="approvedEmail">The display copy of that account's address, or null.</param>
        /// <param name="approvedName">The name the user gave the machine, or null.</param>
        /// <param name="nodeId">The machine created for this pairing, or null while it waits.</param>
        /// <param name="tokenIssuedAt">When the tray first received its answer, or null.</param>
        public NodePairing(
            string? deviceCodeHash,
            string? userCode,
            string? machineName,
            string? osVersion,
            string? appVersion,
            NodeSpecification? hardware,
            string? requestIpCountry,
            string? publicKey,
            NodeKeyKind keyKind,
            DateTimeOffset? expiresAt,
            int? approvedUserId,
            string? approvedEmail,
            string? approvedName,
            Guid? nodeId,
            DateTimeOffset? tokenIssuedAt)
            : base()
        {
            this.deviceCodeHash = deviceCodeHash;
            this.userCode = userCode;
            this.machineName = machineName;
            this.osVersion = osVersion;
            this.appVersion = appVersion;
            this.hardware = Core.Query.Clone(hardware);
            this.requestIpCountry = requestIpCountry;
            this.publicKey = publicKey;
            this.keyKind = keyKind;
            this.expiresAt = expiresAt;
            this.approvedUserId = approvedUserId;
            this.approvedEmail = approvedEmail;
            this.approvedName = approvedName;
            this.nodeId = nodeId;
            this.tokenIssuedAt = tokenIssuedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairing"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePairing">The instance to copy, or null for an empty instance.</param>
        public NodePairing(NodePairing? nodePairing)
            : base(nodePairing)
        {
            if (nodePairing is not null)
            {
                deviceCodeHash = nodePairing.deviceCodeHash;
                userCode = nodePairing.userCode;
                machineName = nodePairing.machineName;
                osVersion = nodePairing.osVersion;
                appVersion = nodePairing.appVersion;
                hardware = Core.Query.Clone(nodePairing.hardware);
                requestIpCountry = nodePairing.requestIpCountry;
                publicKey = nodePairing.publicKey;
                keyKind = nodePairing.keyKind;
                expiresAt = nodePairing.expiresAt;
                approvedUserId = nodePairing.approvedUserId;
                approvedEmail = nodePairing.approvedEmail;
                approvedName = nodePairing.approvedName;
                nodeId = nodePairing.nodeId;
                tokenIssuedAt = nodePairing.tokenIssuedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairing"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePairing(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.
        /// </summary>
        [JsonIgnore]
        public string? DeviceCodeHash => deviceCodeHash;

        /// <summary>
        /// Gets the eight characters shown in the tray and typed by the user.
        /// </summary>
        [JsonIgnore]
        public string? UserCode => userCode;

        /// <summary>
        /// Gets the name of the computer as the tray reported it.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the version of the operating system as reported, or null.
        /// </summary>
        [JsonIgnore]
        public string? OsVersion => osVersion;

        /// <summary>
        /// Gets the version of the tray application as reported, or null.
        /// </summary>
        [JsonIgnore]
        public string? AppVersion => appVersion;

        /// <summary>
        /// Gets the specification of the machine as reported, or null.
        /// </summary>
        [JsonIgnore]
        public NodeSpecification? Hardware => Core.Query.Clone(hardware);

        /// <summary>
        /// Gets the country of the requesting address, or null.
        /// </summary>
        [JsonIgnore]
        public string? RequestIpCountry => requestIpCountry;

        /// <summary>
        /// Gets the public key of the machine, Base64 SubjectPublicKeyInfo.
        /// </summary>
        [JsonIgnore]
        public string? PublicKey => publicKey;

        /// <summary>
        /// Gets the place the key is kept, as reported.
        /// </summary>
        [JsonIgnore]
        public NodeKeyKind KeyKind => keyKind;

        /// <summary>
        /// Gets when the codes stop being valid.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ExpiresAt => expiresAt;

        /// <summary>
        /// Gets the account that approved the pairing, or null while it waits.
        /// </summary>
        [JsonIgnore]
        public int? ApprovedUserId => approvedUserId;

        /// <summary>
        /// Gets the display copy of that account's address, or null.
        /// </summary>
        [JsonIgnore]
        public string? ApprovedEmail => approvedEmail;

        /// <summary>
        /// Gets the name the user gave the machine, or null.
        /// </summary>
        [JsonIgnore]
        public string? ApprovedName => approvedName;

        /// <summary>
        /// Gets the machine created for this pairing, or null while it waits.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets when the tray first received its answer, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? TokenIssuedAt => tokenIssuedAt;
    }
}