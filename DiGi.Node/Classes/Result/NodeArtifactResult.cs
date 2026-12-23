using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// An artifact an account can use, as the commit of its upload gives it.
    /// </summary>
    public class NodeArtifactResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeArtifactKind kind;

        [JsonInclude, JsonPropertyName(nameof(TypeNames))]
        private readonly List<string>? typeNames;

        [JsonInclude, JsonPropertyName(nameof(ElementCount))]
        private readonly int? elementCount;

        [JsonInclude, JsonPropertyName(nameof(StoredBytes))]
        private readonly long storedBytes;

        [JsonInclude, JsonPropertyName(nameof(ContentBytes))]
        private readonly long contentBytes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactResult"/> class.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="nodeArtifactKind">What the artifact holds.</param>
        /// <param name="typeNames">The full names of the types of its elements, or null for a file.</param>
        /// <param name="elementCount">The number of its elements, or null for a file.</param>
        /// <param name="storedBytes">Its size as stored, compressed.</param>
        /// <param name="contentBytes">Its uncompressed size.</param>
        public NodeArtifactResult(string? sha256, NodeArtifactKind nodeArtifactKind, IEnumerable<string>? typeNames, int? elementCount, long storedBytes, long contentBytes)
            : base()
        {
            this.sha256 = sha256;
            kind = nodeArtifactKind;
            this.typeNames = typeNames is null ? null : [.. typeNames];
            this.elementCount = elementCount;
            this.storedBytes = storedBytes;
            this.contentBytes = contentBytes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeArtifactResult">The instance to copy, or null for an empty instance.</param>
        public NodeArtifactResult(NodeArtifactResult? nodeArtifactResult)
            : base(nodeArtifactResult)
        {
            if (nodeArtifactResult is not null)
            {
                sha256 = nodeArtifactResult.sha256;
                kind = nodeArtifactResult.kind;
                typeNames = nodeArtifactResult.typeNames is null ? null : [.. nodeArtifactResult.typeNames];
                elementCount = nodeArtifactResult.elementCount;
                storedBytes = nodeArtifactResult.storedBytes;
                contentBytes = nodeArtifactResult.contentBytes;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeArtifactResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the artifact.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets what the artifact holds.
        /// </summary>
        [JsonIgnore]
        public NodeArtifactKind Kind => kind;

        /// <summary>
        /// Gets the full names of the types of its elements, or null for a file.
        /// </summary>
        [JsonIgnore]
        public List<string>? TypeNames => typeNames is null ? null : [.. typeNames];

        /// <summary>
        /// Gets the number of its elements, or null for a file.
        /// </summary>
        [JsonIgnore]
        public int? ElementCount => elementCount;

        /// <summary>
        /// Gets its size as stored, compressed.
        /// </summary>
        [JsonIgnore]
        public long StoredBytes => storedBytes;

        /// <summary>
        /// Gets its uncompressed size.
        /// </summary>
        [JsonIgnore]
        public long ContentBytes => contentBytes;
    }
}
