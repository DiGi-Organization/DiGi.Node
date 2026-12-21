using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The waiting pairing request shown on the approval page.
    /// </summary>
    public class NodePairingLookupResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(OsVersion))]
        private readonly string? osVersion;

        [JsonInclude, JsonPropertyName(nameof(Country))]
        private readonly string? country;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingLookupResult"/> class.
        /// </summary>
        /// <param name="machineName">The name of the computer.</param>
        /// <param name="osVersion">The version of the operating system.</param>
        /// <param name="country">The country of the requesting address, or null.</param>
        public NodePairingLookupResult(string? machineName, string? osVersion, string? country)
            : base()
        {
            this.machineName = machineName;
            this.osVersion = osVersion;
            this.country = country;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingLookupResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePairingLookupResult">The instance to copy, or null for an empty instance.</param>
        public NodePairingLookupResult(NodePairingLookupResult? nodePairingLookupResult)
            : base(nodePairingLookupResult)
        {
            if (nodePairingLookupResult is not null)
            {
                machineName = nodePairingLookupResult.machineName;
                osVersion = nodePairingLookupResult.osVersion;
                country = nodePairingLookupResult.country;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingLookupResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePairingLookupResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the computer.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the version of the operating system.
        /// </summary>
        [JsonIgnore]
        public string? OsVersion => osVersion;

        /// <summary>
        /// Gets the country of the requesting address, or null.
        /// </summary>
        [JsonIgnore]
        public string? Country => country;
    }
}