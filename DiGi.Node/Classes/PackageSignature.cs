using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The signature of a manifest. It is sent beside the manifest, not inside it.
    /// </summary>
    public class PackageSignature : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Algorithm))]
        private readonly NodeSignatureAlgorithm algorithm;

        [JsonInclude, JsonPropertyName(nameof(KeyId))]
        private readonly string? keyId;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly string? value;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageSignature"/> class.
        /// </summary>
        /// <param name="nodeSignatureAlgorithm">The algorithm.</param>
        /// <param name="keyId">The id of the key that signed.</param>
        /// <param name="value">The signature as Base64 text of 64 bytes.</param>
        public PackageSignature(NodeSignatureAlgorithm nodeSignatureAlgorithm, string? keyId, string? value)
            : base()
        {
            algorithm = nodeSignatureAlgorithm;
            this.keyId = keyId;
            this.value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageSignature"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageSignature">The instance to copy, or null for an empty instance.</param>
        public PackageSignature(PackageSignature? packageSignature)
            : base(packageSignature)
        {
            if (packageSignature is not null)
            {
                algorithm = packageSignature.algorithm;
                keyId = packageSignature.keyId;
                value = packageSignature.value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageSignature"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageSignature(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the algorithm.
        /// </summary>
        [JsonIgnore]
        public NodeSignatureAlgorithm Algorithm => algorithm;

        /// <summary>
        /// Gets the id of the key that signed.
        /// </summary>
        [JsonIgnore]
        public string? KeyId => keyId;

        /// <summary>
        /// Gets the signature as Base64 text of 64 bytes.
        /// </summary>
        [JsonIgnore]
        public string? Value => value;
    }
}
