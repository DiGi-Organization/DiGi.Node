using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Answers with the id of the machine an action applied to.
    /// </summary>
    public class NodeIdResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid nodeId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeIdResult"/> class.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        public NodeIdResult(Guid nodeId)
            : base()
        {
            this.nodeId = nodeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeIdResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeIdResult">The instance to copy, or null for an empty instance.</param>
        public NodeIdResult(NodeIdResult? nodeIdResult)
            : base(nodeIdResult)
        {
            if (nodeIdResult is not null)
            {
                nodeId = nodeIdResult.nodeId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeIdResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeIdResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the machine.
        /// </summary>
        [JsonIgnore]
        public Guid NodeId => nodeId;
    }
}