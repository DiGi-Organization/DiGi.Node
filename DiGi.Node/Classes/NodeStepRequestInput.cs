using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One input of a job that runs a step. The lists run in parallel: the same place in each belongs to the same artifact.
    /// </summary>
    public class NodeStepRequestInput : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeArtifactKind kind;

        [JsonInclude, JsonPropertyName(nameof(ExpectedCount))]
        private readonly int expectedCount;

        [JsonInclude, JsonPropertyName(nameof(ActualCount))]
        private readonly int actualCount;

        [JsonInclude, JsonPropertyName(nameof(Sha256s))]
        private readonly List<string>? sha256s;

        [JsonInclude, JsonPropertyName(nameof(FileNames))]
        private readonly List<string>? fileNames;

        [JsonInclude, JsonPropertyName(nameof(MediaTypes))]
        private readonly List<string>? mediaTypes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepRequestInput"/> class.
        /// </summary>
        /// <param name="name">The name of the input in the manifest of the package.</param>
        /// <param name="nodeArtifactKind">The kind of the artifacts.</param>
        /// <param name="expectedCount">The number of elements there should be.</param>
        /// <param name="actualCount">The number of elements there are. It is lower when elements of a mapped step failed within the limit of the workflow.</param>
        /// <param name="sha256s">The ids of the artifacts, in their order.</param>
        /// <param name="fileNames">The file names, empty where a file has none, or null for objects.</param>
        /// <param name="mediaTypes">The media types, or null for objects.</param>
        public NodeStepRequestInput(string? name, NodeArtifactKind nodeArtifactKind, int expectedCount, int actualCount, IEnumerable<string>? sha256s, IEnumerable<string>? fileNames, IEnumerable<string>? mediaTypes)
            : base()
        {
            this.name = name;
            kind = nodeArtifactKind;
            this.expectedCount = expectedCount;
            this.actualCount = actualCount;
            this.sha256s = sha256s is null ? null : [.. sha256s];
            this.fileNames = fileNames is null ? null : [.. fileNames];
            this.mediaTypes = mediaTypes is null ? null : [.. mediaTypes];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepRequestInput"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeStepRequestInput">The instance to copy, or null for an empty instance.</param>
        public NodeStepRequestInput(NodeStepRequestInput? nodeStepRequestInput)
            : base(nodeStepRequestInput)
        {
            if (nodeStepRequestInput is not null)
            {
                name = nodeStepRequestInput.name;
                kind = nodeStepRequestInput.kind;
                expectedCount = nodeStepRequestInput.expectedCount;
                actualCount = nodeStepRequestInput.actualCount;
                sha256s = nodeStepRequestInput.sha256s is null ? null : [.. nodeStepRequestInput.sha256s];
                fileNames = nodeStepRequestInput.fileNames is null ? null : [.. nodeStepRequestInput.fileNames];
                mediaTypes = nodeStepRequestInput.mediaTypes is null ? null : [.. nodeStepRequestInput.mediaTypes];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepRequestInput"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeStepRequestInput(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the input in the manifest of the package.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the kind of the artifacts.
        /// </summary>
        [JsonIgnore]
        public NodeArtifactKind Kind => kind;

        /// <summary>
        /// Gets the number of elements there should be.
        /// </summary>
        [JsonIgnore]
        public int ExpectedCount => expectedCount;

        /// <summary>
        /// Gets the number of elements there are. It is lower when elements of a mapped step failed within the limit of the workflow.
        /// </summary>
        [JsonIgnore]
        public int ActualCount => actualCount;

        /// <summary>
        /// Gets the ids of the artifacts, in their order.
        /// </summary>
        [JsonIgnore]
        public List<string>? Sha256s => sha256s is null ? null : [.. sha256s];

        /// <summary>
        /// Gets the file names, empty where a file has none, or null for objects.
        /// </summary>
        [JsonIgnore]
        public List<string>? FileNames => fileNames is null ? null : [.. fileNames];

        /// <summary>
        /// Gets the media types, or null for objects.
        /// </summary>
        [JsonIgnore]
        public List<string>? MediaTypes => mediaTypes is null ? null : [.. mediaTypes];
    }
}
