using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The current installer of DiGi Node that the download page shows.
    /// </summary>
    public class NodeRelease : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(ReleasedAt))]
        private readonly DateTimeOffset? releasedAt;

        [JsonInclude, JsonPropertyName(nameof(Size))]
        private readonly long size;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(FileName))]
        private readonly string? fileName;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRelease"/> class.
        /// </summary>
        /// <param name="version">The version of the installer, or null when it is unknown.</param>
        /// <param name="releasedAt">The moment the installer was released, or null when it is unknown.</param>
        /// <param name="size">The size of the installer in bytes.</param>
        /// <param name="sha256">The SHA-256 hash of the installer as lower-case hexadecimal, or null when it is unknown.</param>
        /// <param name="fileName">The file name of the installer, or null when it is unknown.</param>
        public NodeRelease(string? version, DateTimeOffset? releasedAt, long size, string? sha256, string? fileName)
            : base()
        {
            this.version = version;
            this.releasedAt = releasedAt;
            this.size = size;
            this.sha256 = sha256;
            this.fileName = fileName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRelease"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRelease">The instance to copy, or null for an empty instance.</param>
        public NodeRelease(NodeRelease? nodeRelease)
            : base(nodeRelease)
        {
            if (nodeRelease is not null)
            {
                version = nodeRelease.version;
                releasedAt = nodeRelease.releasedAt;
                size = nodeRelease.size;
                sha256 = nodeRelease.sha256;
                fileName = nodeRelease.fileName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRelease"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRelease(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the version of the installer, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the moment the installer was released, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ReleasedAt => releasedAt;

        /// <summary>
        /// Gets the size of the installer in bytes.
        /// </summary>
        [JsonIgnore]
        public long Size => size;

        /// <summary>
        /// Gets the SHA-256 hash of the installer as lower-case hexadecimal, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the file name of the installer, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? FileName => fileName;
    }
}