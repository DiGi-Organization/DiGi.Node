using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Whether one machine can run a package.
    /// </summary>
    public class NodeMachineFit : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid nodeId;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeStatus status;

        [JsonInclude, JsonPropertyName(nameof(Fit))]
        private readonly NodeFitResult? fit;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineFit"/> class.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        /// <param name="name">The name of the machine, or null when it is unknown.</param>
        /// <param name="status">The status of the machine.</param>
        /// <param name="fit">The verdict and the reasons, or null when they are unknown.</param>
        public NodeMachineFit(Guid nodeId, string? name, NodeStatus status, NodeFitResult? fit)
            : base()
        {
            this.nodeId = nodeId;
            this.name = name;
            this.status = status;
            this.fit = Core.Query.Clone(fit);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineFit"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeMachineFit">The instance to copy, or null for an empty instance.</param>
        public NodeMachineFit(NodeMachineFit? nodeMachineFit)
            : base(nodeMachineFit)
        {
            if (nodeMachineFit is not null)
            {
                nodeId = nodeMachineFit.nodeId;
                name = nodeMachineFit.name;
                status = nodeMachineFit.status;
                fit = Core.Query.Clone(nodeMachineFit.fit);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineFit"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeMachineFit(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the machine.
        /// </summary>
        [JsonIgnore]
        public Guid NodeId => nodeId;

        /// <summary>
        /// Gets the name of the machine, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the status of the machine.
        /// </summary>
        [JsonIgnore]
        public NodeStatus Status => status;

        /// <summary>
        /// Gets the verdict and the reasons, or null when they are unknown.
        /// </summary>
        [JsonIgnore]
        public NodeFitResult? Fit => Core.Query.Clone(fit);
    }
}