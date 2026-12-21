using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The manifest of a package with its signature.
    /// </summary>
    public class NodeSignedManifestResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Manifest))]
        private readonly string? manifest;

        [JsonInclude, JsonPropertyName(nameof(Signature))]
        private readonly PackageSignature? signature;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSignedManifestResult"/> class.
        /// </summary>
        /// <param name="manifest">The exact bytes of the manifest, Base64.</param>
        /// <param name="signature">The signature over the manifest, or null.</param>
        public NodeSignedManifestResult(string? manifest, PackageSignature? signature)
            : base()
        {
            this.manifest = manifest;
            this.signature = Core.Query.Clone(signature);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSignedManifestResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSignedManifestResult">The instance to copy, or null for an empty instance.</param>
        public NodeSignedManifestResult(NodeSignedManifestResult? nodeSignedManifestResult)
            : base(nodeSignedManifestResult)
        {
            if (nodeSignedManifestResult is not null)
            {
                manifest = nodeSignedManifestResult.manifest;
                signature = Core.Query.Clone(nodeSignedManifestResult.signature);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSignedManifestResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSignedManifestResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the exact bytes of the manifest, Base64.
        /// </summary>
        [JsonIgnore]
        public string? Manifest => manifest;

        /// <summary>
        /// Gets the signature over the manifest, or null.
        /// </summary>
        [JsonIgnore]
        public PackageSignature? Signature => Core.Query.Clone(signature);
    }
}