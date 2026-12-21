using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Every machine of the caller for one package, best first.
    /// </summary>
    public class NodeMachineFitsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeMachineFits))]
        private readonly List<NodeMachineFit>? nodeMachineFits;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineFitsResult"/> class.
        /// </summary>
        /// <param name="nodeMachineFits">The machines, best first.</param>
        public NodeMachineFitsResult(IEnumerable<NodeMachineFit>? nodeMachineFits)
            : base()
        {
            this.nodeMachineFits = Core.Query.CloneAndFilterNulls(nodeMachineFits);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineFitsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeMachineFitsResult">The instance to copy, or null for an empty instance.</param>
        public NodeMachineFitsResult(NodeMachineFitsResult? nodeMachineFitsResult)
            : base(nodeMachineFitsResult)
        {
            if (nodeMachineFitsResult is not null)
            {
                nodeMachineFits = Core.Query.CloneAndFilterNulls(nodeMachineFitsResult.nodeMachineFits);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineFitsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeMachineFitsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the machines, best first.
        /// </summary>
        [JsonIgnore]
        public List<NodeMachineFit>? NodeMachineFits => Core.Query.CloneAndFilterNulls(nodeMachineFits);
    }
}