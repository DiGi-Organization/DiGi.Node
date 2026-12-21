using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A published package.
    /// </summary>
    public class NodePackagePublishResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagePublishResult"/> class.
        /// </summary>
        /// <param name="id">The id of the package.</param>
        /// <param name="sha256">The SHA-256 of the package ZIP, or null.</param>
        public NodePackagePublishResult(Guid id, string? sha256)
            : base()
        {
            this.id = id;
            this.sha256 = sha256;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagePublishResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackagePublishResult">The instance to copy, or null for an empty instance.</param>
        public NodePackagePublishResult(NodePackagePublishResult? nodePackagePublishResult)
            : base(nodePackagePublishResult)
        {
            if (nodePackagePublishResult is not null)
            {
                id = nodePackagePublishResult.id;
                sha256 = nodePackagePublishResult.sha256;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagePublishResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackagePublishResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the package.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the SHA-256 of the package ZIP, or null.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;
    }
}