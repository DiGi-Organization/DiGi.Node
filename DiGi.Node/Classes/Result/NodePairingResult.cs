using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer to the start of a pairing.
    /// </summary>
    public class NodePairingResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(DeviceCode))]
        private readonly string? deviceCode;

        [JsonInclude, JsonPropertyName(nameof(UserCode))]
        private readonly string? userCode;

        [JsonInclude, JsonPropertyName(nameof(VerificationUri))]
        private readonly string? verificationUri;

        [JsonInclude, JsonPropertyName(nameof(ExpiresIn))]
        private readonly int expiresIn;

        [JsonInclude, JsonPropertyName(nameof(Interval))]
        private readonly int interval;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingResult"/> class.
        /// </summary>
        /// <param name="deviceCode">The secret code the tray polls with.</param>
        /// <param name="userCode">The code the user types or confirms.</param>
        /// <param name="verificationUri">The page where the user approves.</param>
        /// <param name="expiresIn">The number of seconds the codes stay valid.</param>
        /// <param name="interval">The shortest number of seconds between two polls.</param>
        public NodePairingResult(string? deviceCode, string? userCode, string? verificationUri, int expiresIn, int interval)
            : base()
        {
            this.deviceCode = deviceCode;
            this.userCode = userCode;
            this.verificationUri = verificationUri;
            this.expiresIn = expiresIn;
            this.interval = interval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePairingResult">The instance to copy, or null for an empty instance.</param>
        public NodePairingResult(NodePairingResult? nodePairingResult)
            : base(nodePairingResult)
        {
            if (nodePairingResult is not null)
            {
                deviceCode = nodePairingResult.deviceCode;
                userCode = nodePairingResult.userCode;
                verificationUri = nodePairingResult.verificationUri;
                expiresIn = nodePairingResult.expiresIn;
                interval = nodePairingResult.interval;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePairingResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the secret code the tray polls with.
        /// </summary>
        [JsonIgnore]
        public string? DeviceCode => deviceCode;

        /// <summary>
        /// Gets the code the user types or confirms.
        /// </summary>
        [JsonIgnore]
        public string? UserCode => userCode;

        /// <summary>
        /// Gets the page where the user approves.
        /// </summary>
        [JsonIgnore]
        public string? VerificationUri => verificationUri;

        /// <summary>
        /// Gets the number of seconds the codes stay valid.
        /// </summary>
        [JsonIgnore]
        public int ExpiresIn => expiresIn;

        /// <summary>
        /// Gets the shortest number of seconds between two polls.
        /// </summary>
        [JsonIgnore]
        public int Interval => interval;
    }
}