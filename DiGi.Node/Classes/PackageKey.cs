using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The public half of a signing key.
    /// </summary>
    public class PackageKey : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(KeyId))]
        private readonly string? keyId;

        [JsonInclude, JsonPropertyName(nameof(PublicKey))]
        private readonly string? publicKey;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageKey"/> class.
        /// </summary>
        /// <param name="keyId">The id of the key.</param>
        /// <param name="publicKey">The P-256 public key (SubjectPublicKeyInfo) as Base64 text.</param>
        public PackageKey(string? keyId, string? publicKey)
            : base()
        {
            this.keyId = keyId;
            this.publicKey = publicKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageKey"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageKey">The instance to copy, or null for an empty instance.</param>
        public PackageKey(PackageKey? packageKey)
            : base(packageKey)
        {
            if (packageKey is not null)
            {
                keyId = packageKey.keyId;
                publicKey = packageKey.publicKey;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageKey"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageKey(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the key.
        /// </summary>
        [JsonIgnore]
        public string? KeyId => keyId;

        /// <summary>
        /// Gets the P-256 public key (SubjectPublicKeyInfo) as Base64 text.
        /// </summary>
        [JsonIgnore]
        public string? PublicKey => publicKey;
    }
}
