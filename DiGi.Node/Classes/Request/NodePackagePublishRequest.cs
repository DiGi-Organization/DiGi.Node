using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Publishes a package.
    /// </summary>
    public class NodePackagePublishRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Signature))]
        private readonly PackageSignature? signature;

        [JsonInclude, JsonPropertyName(nameof(Content))]
        private readonly string? content;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagePublishRequest"/> class.
        /// </summary>
        /// <param name="signature">The signature over the manifest inside the package, or null when it is unknown.</param>
        /// <param name="content">The package ZIP as Base64, or null when it is unknown.</param>
        public NodePackagePublishRequest(PackageSignature? signature, string? content)
            : base()
        {
            this.signature = Core.Query.Clone(signature);
            this.content = content;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagePublishRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackagePublishRequest">The instance to copy, or null for an empty instance.</param>
        public NodePackagePublishRequest(NodePackagePublishRequest? nodePackagePublishRequest)
            : base(nodePackagePublishRequest)
        {
            if (nodePackagePublishRequest is not null)
            {
                signature = Core.Query.Clone(nodePackagePublishRequest.signature);
                content = nodePackagePublishRequest.content;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagePublishRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackagePublishRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the signature over the manifest inside the package, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public PackageSignature? Signature => Core.Query.Clone(signature);

        /// <summary>
        /// Gets the package ZIP as Base64, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Content => content;
    }
}