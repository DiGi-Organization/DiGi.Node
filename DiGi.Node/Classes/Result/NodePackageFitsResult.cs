using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Every runnable package for one machine.
    /// </summary>
    public class NodePackageFitsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodePackageFits))]
        private readonly List<NodePackageFit>? nodePackageFits;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageFitsResult"/> class.
        /// </summary>
        /// <param name="nodePackageFits">The packages.</param>
        public NodePackageFitsResult(IEnumerable<NodePackageFit>? nodePackageFits)
            : base()
        {
            this.nodePackageFits = Core.Query.CloneAndFilterNulls(nodePackageFits);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageFitsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackageFitsResult">The instance to copy, or null for an empty instance.</param>
        public NodePackageFitsResult(NodePackageFitsResult? nodePackageFitsResult)
            : base(nodePackageFitsResult)
        {
            if (nodePackageFitsResult is not null)
            {
                nodePackageFits = Core.Query.CloneAndFilterNulls(nodePackageFitsResult.nodePackageFits);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageFitsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackageFitsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the packages.
        /// </summary>
        [JsonIgnore]
        public List<NodePackageFit>? NodePackageFits => Core.Query.CloneAndFilterNulls(nodePackageFits);
    }
}