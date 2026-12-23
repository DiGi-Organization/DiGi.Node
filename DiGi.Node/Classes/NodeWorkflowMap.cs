using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// How a step is spread over the elements of a collection (18 §5.2).
    /// </summary>
    public class NodeWorkflowMap : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Over))]
        private readonly string? over;

        [JsonInclude, JsonPropertyName(nameof(BatchSize))]
        private readonly int? batchSize;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowMap"/> class.
        /// </summary>
        /// <param name="over">The binding that names the collection.</param>
        /// <param name="batchSize">The number of elements one job takes. Null means one.</param>
        public NodeWorkflowMap(string? over, int? batchSize)
            : base()
        {
            this.over = over;
            this.batchSize = batchSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowMap"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowMap">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowMap(NodeWorkflowMap? nodeWorkflowMap)
            : base(nodeWorkflowMap)
        {
            if (nodeWorkflowMap is not null)
            {
                over = nodeWorkflowMap.over;
                batchSize = nodeWorkflowMap.batchSize;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowMap"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowMap(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the binding that names the collection.
        /// </summary>
        [JsonIgnore]
        public string? Over => over;

        /// <summary>
        /// Gets the number of elements one job takes. Null means one.
        /// </summary>
        [JsonIgnore]
        public int? BatchSize => batchSize;
    }
}
