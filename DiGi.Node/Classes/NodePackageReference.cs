using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The package a claimed job runs.
    /// </summary>
    public class NodePackageReference : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(ManifestSha256))]
        private readonly string? manifestSha256;

        [JsonInclude, JsonPropertyName(nameof(Trust))]
        private readonly PackageTrust trust;

        [JsonInclude, JsonPropertyName(nameof(EntryPoint))]
        private readonly PackageEntryPoint? entryPoint;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageReference"/> class.
        /// </summary>
        /// <param name="sha256">The SHA-256 of the package ZIP as lower-case hexadecimal, or null when it is unknown.</param>
        /// <param name="manifestSha256">The SHA-256 of the manifest as lower-case hexadecimal, or null when it is unknown.</param>
        /// <param name="trust">The trust level of the package.</param>
        /// <param name="entryPoint">The type to run, or null when the package declares none.</param>
        public NodePackageReference(string? sha256, string? manifestSha256, PackageTrust trust, PackageEntryPoint? entryPoint)
            : base()
        {
            this.sha256 = sha256;
            this.manifestSha256 = manifestSha256;
            this.trust = trust;
            this.entryPoint = Core.Query.Clone(entryPoint);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageReference"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackageReference">The instance to copy, or null for an empty instance.</param>
        public NodePackageReference(NodePackageReference? nodePackageReference)
            : base(nodePackageReference)
        {
            if (nodePackageReference is not null)
            {
                sha256 = nodePackageReference.sha256;
                manifestSha256 = nodePackageReference.manifestSha256;
                trust = nodePackageReference.trust;
                entryPoint = Core.Query.Clone(nodePackageReference.entryPoint);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageReference"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackageReference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the SHA-256 of the package ZIP as lower-case hexadecimal, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the SHA-256 of the manifest as lower-case hexadecimal, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? ManifestSha256 => manifestSha256;

        /// <summary>
        /// Gets the trust level of the package.
        /// </summary>
        [JsonIgnore]
        public PackageTrust Trust => trust;

        /// <summary>
        /// Gets the type to run, or null when the package declares none.
        /// </summary>
        [JsonIgnore]
        public PackageEntryPoint? EntryPoint => Core.Query.Clone(entryPoint);
    }
}