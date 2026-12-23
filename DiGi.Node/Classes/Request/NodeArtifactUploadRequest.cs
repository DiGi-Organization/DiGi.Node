using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Starts an upload of an artifact: what it will be, before the first byte is sent (18 §5.6).
    /// </summary>
    public class NodeArtifactUploadRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeArtifactKind kind;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(MediaType))]
        private readonly string? mediaType;

        [JsonInclude, JsonPropertyName(nameof(FileName))]
        private readonly string? fileName;

        [JsonInclude, JsonPropertyName(nameof(OutputName))]
        private readonly string? outputName;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUploadRequest"/> class.
        /// </summary>
        /// <param name="nodeArtifactKind">What the artifact holds.</param>
        /// <param name="sha256">The id the content will have (18 §4.1), checked at the commit.</param>
        /// <param name="mediaType">The media type of a file, or null for objects.</param>
        /// <param name="fileName">The name of the file, a label that is never used as a path, or null.</param>
        /// <param name="outputName">The declared output of the job, or null for an upload of a user.</param>
        public NodeArtifactUploadRequest(NodeArtifactKind nodeArtifactKind, string? sha256, string? mediaType, string? fileName, string? outputName)
            : base()
        {
            kind = nodeArtifactKind;
            this.sha256 = sha256;
            this.mediaType = mediaType;
            this.fileName = fileName;
            this.outputName = outputName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUploadRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeArtifactUploadRequest">The instance to copy, or null for an empty instance.</param>
        public NodeArtifactUploadRequest(NodeArtifactUploadRequest? nodeArtifactUploadRequest)
            : base(nodeArtifactUploadRequest)
        {
            if (nodeArtifactUploadRequest is not null)
            {
                kind = nodeArtifactUploadRequest.kind;
                sha256 = nodeArtifactUploadRequest.sha256;
                mediaType = nodeArtifactUploadRequest.mediaType;
                fileName = nodeArtifactUploadRequest.fileName;
                outputName = nodeArtifactUploadRequest.outputName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUploadRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeArtifactUploadRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets what the artifact holds.
        /// </summary>
        [JsonIgnore]
        public NodeArtifactKind Kind => kind;

        /// <summary>
        /// Gets the id the content will have (18 §4.1), checked at the commit.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the media type of a file, or null for objects.
        /// </summary>
        [JsonIgnore]
        public string? MediaType => mediaType;

        /// <summary>
        /// Gets the name of the file, a label that is never used as a path, or null.
        /// </summary>
        [JsonIgnore]
        public string? FileName => fileName;

        /// <summary>
        /// Gets the declared output of the job, or null for an upload of a user.
        /// </summary>
        [JsonIgnore]
        public string? OutputName => outputName;
    }
}
