using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What reading the whole content of an artifact found (18 §4.1, §4.4).
    /// </summary>
    public class NodeArtifactContentResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(ContentBytes))]
        private readonly long contentBytes;

        [JsonInclude, JsonPropertyName(nameof(ElementCount))]
        private readonly int? elementCount;

        [JsonInclude, JsonPropertyName(nameof(TypeNames))]
        private readonly List<string>? typeNames;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactContentResult"/> class.
        /// </summary>
        /// <param name="message">The first rule the content breaks, or null when it keeps them all.</param>
        /// <param name="sha256">The id of the artifact as lower-case hexadecimal, or null for a refused content.</param>
        /// <param name="contentBytes">The size of the uncompressed content that was read.</param>
        /// <param name="elementCount">The number of elements of an artifact of objects; null for a file and for a refused content.</param>
        /// <param name="typeNames">The full type names of the elements, each once and in ordinal order; null for a file and for a refused content.</param>
        public NodeArtifactContentResult(string? message, string? sha256, long contentBytes, int? elementCount, IEnumerable<string>? typeNames)
            : base()
        {
            this.message = message;
            this.sha256 = sha256;
            this.contentBytes = contentBytes;
            this.elementCount = elementCount;
            this.typeNames = typeNames is null ? null : [.. typeNames];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactContentResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeArtifactContentResult">The instance to copy, or null for an empty instance.</param>
        public NodeArtifactContentResult(NodeArtifactContentResult? nodeArtifactContentResult)
            : base(nodeArtifactContentResult)
        {
            if (nodeArtifactContentResult is not null)
            {
                message = nodeArtifactContentResult.message;
                sha256 = nodeArtifactContentResult.sha256;
                contentBytes = nodeArtifactContentResult.contentBytes;
                elementCount = nodeArtifactContentResult.elementCount;
                typeNames = nodeArtifactContentResult.typeNames is null ? null : [.. nodeArtifactContentResult.typeNames];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactContentResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeArtifactContentResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the first rule the content breaks, or null when it keeps them all.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets the id of the artifact as lower-case hexadecimal, or null for a refused content.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the size of the uncompressed content that was read.
        /// </summary>
        [JsonIgnore]
        public long ContentBytes => contentBytes;

        /// <summary>
        /// Gets the number of elements of an artifact of objects; null for a file and for a refused content.
        /// </summary>
        [JsonIgnore]
        public int? ElementCount => elementCount;

        /// <summary>
        /// Gets the full type names of the elements, each once and in ordinal order; null for a file and for a refused content.
        /// </summary>
        [JsonIgnore]
        public List<string>? TypeNames => typeNames is null ? null : [.. typeNames];
    }
}
