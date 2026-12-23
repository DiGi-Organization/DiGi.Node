using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// An upload of an artifact that was started. Its parts are sent under this id.
    /// </summary>
    public class NodeArtifactUploadResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(UploadId))]
        private readonly Guid uploadId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUploadResult"/> class.
        /// </summary>
        /// <param name="uploadId">The id of the upload.</param>
        public NodeArtifactUploadResult(Guid uploadId)
            : base()
        {
            this.uploadId = uploadId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUploadResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeArtifactUploadResult">The instance to copy, or null for an empty instance.</param>
        public NodeArtifactUploadResult(NodeArtifactUploadResult? nodeArtifactUploadResult)
            : base(nodeArtifactUploadResult)
        {
            if (nodeArtifactUploadResult is not null)
            {
                uploadId = nodeArtifactUploadResult.uploadId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUploadResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeArtifactUploadResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the upload.
        /// </summary>
        [JsonIgnore]
        public Guid UploadId => uploadId;
    }
}
