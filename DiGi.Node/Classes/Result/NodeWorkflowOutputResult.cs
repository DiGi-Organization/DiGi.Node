using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One artifact of the result of a workflow.
    /// </summary>
    public class NodeWorkflowOutputResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(StepId))]
        private readonly string? stepId;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(FileName))]
        private readonly string? fileName;

        [JsonInclude, JsonPropertyName(nameof(MediaType))]
        private readonly string? mediaType;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowOutputResult"/> class.
        /// </summary>
        /// <param name="stepId">The step that made it.</param>
        /// <param name="name">The name of the output in the manifest of the package.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="fileName">The file name of an artifact that is a file, or null.</param>
        /// <param name="mediaType">The media type of an artifact that is a file, or null.</param>
        public NodeWorkflowOutputResult(string? stepId, string? name, string? sha256, string? fileName, string? mediaType)
            : base()
        {
            this.stepId = stepId;
            this.name = name;
            this.sha256 = sha256;
            this.fileName = fileName;
            this.mediaType = mediaType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowOutputResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowOutputResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowOutputResult(NodeWorkflowOutputResult? nodeWorkflowOutputResult)
            : base(nodeWorkflowOutputResult)
        {
            if (nodeWorkflowOutputResult is not null)
            {
                stepId = nodeWorkflowOutputResult.stepId;
                name = nodeWorkflowOutputResult.name;
                sha256 = nodeWorkflowOutputResult.sha256;
                fileName = nodeWorkflowOutputResult.fileName;
                mediaType = nodeWorkflowOutputResult.mediaType;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowOutputResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowOutputResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the step that made it.
        /// </summary>
        [JsonIgnore]
        public string? StepId => stepId;

        /// <summary>
        /// Gets the name of the output in the manifest of the package.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the id of the artifact.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the file name of an artifact that is a file, or null.
        /// </summary>
        [JsonIgnore]
        public string? FileName => fileName;

        /// <summary>
        /// Gets the media type of an artifact that is a file, or null.
        /// </summary>
        [JsonIgnore]
        public string? MediaType => mediaType;
    }
}
