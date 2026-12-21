using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A package a user can run.
    /// </summary>
    public class NodePackage : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(Manifest))]
        private readonly PackageManifest? manifest;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(DisabledAt))]
        private readonly DateTimeOffset? disabledAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackage"/> class.
        /// </summary>
        /// <param name="id">The id of the package.</param>
        /// <param name="sha256">The SHA-256 of the package ZIP, or null when it is unknown.</param>
        /// <param name="manifest">The manifest, with the parameter schema and the requirements, or null when it is unknown.</param>
        /// <param name="createdAt">The time it was published, or null when it is unknown.</param>
        /// <param name="disabledAt">The time it was disabled, or null while it is enabled.</param>
        public NodePackage(Guid id, string? sha256, PackageManifest? manifest, DateTimeOffset? createdAt, DateTimeOffset? disabledAt)
            : base()
        {
            this.id = id;
            this.sha256 = sha256;
            this.manifest = Core.Query.Clone(manifest);
            this.createdAt = createdAt;
            this.disabledAt = disabledAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackage"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackage">The instance to copy, or null for an empty instance.</param>
        public NodePackage(NodePackage? nodePackage)
            : base(nodePackage)
        {
            if (nodePackage is not null)
            {
                id = nodePackage.id;
                sha256 = nodePackage.sha256;
                manifest = Core.Query.Clone(nodePackage.manifest);
                createdAt = nodePackage.createdAt;
                disabledAt = nodePackage.disabledAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackage"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackage(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the package.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the SHA-256 of the package ZIP, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the manifest, with the parameter schema and the requirements, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public PackageManifest? Manifest => Core.Query.Clone(manifest);

        /// <summary>
        /// Gets the time it was published, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time it was disabled, or null while it is enabled.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? DisabledAt => disabledAt;
    }
}