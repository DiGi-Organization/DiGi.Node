using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The verdict whether a machine can run a package, with everything it lacks.
    /// </summary>
    public class NodeFitResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeFit))]
        private readonly NodeFit nodeFit;

        [JsonInclude, JsonPropertyName(nameof(NodeFitItems))]
        private readonly List<NodeFitItem>? nodeFitItems;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeFitResult"/> class.
        /// </summary>
        /// <param name="nodeFit">The verdict.</param>
        /// <param name="nodeFitItems">The unmet requirements, minimums first.</param>
        public NodeFitResult(NodeFit nodeFit, IEnumerable<NodeFitItem>? nodeFitItems)
            : base()
        {
            this.nodeFit = nodeFit;
            this.nodeFitItems = Core.Query.CloneAndFilterNulls(nodeFitItems);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeFitResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeFitResult">The instance to copy, or null for an empty instance.</param>
        public NodeFitResult(NodeFitResult? nodeFitResult)
            : base(nodeFitResult)
        {
            if (nodeFitResult is not null)
            {
                nodeFit = nodeFitResult.nodeFit;
                nodeFitItems = Core.Query.CloneAndFilterNulls(nodeFitResult.nodeFitItems);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeFitResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeFitResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the verdict.
        /// </summary>
        [JsonIgnore]
        public NodeFit NodeFit => nodeFit;

        /// <summary>
        /// Gets the unmet requirements, minimums first.
        /// </summary>
        [JsonIgnore]
        public List<NodeFitItem>? NodeFitItems => Core.Query.CloneAndFilterNulls(nodeFitItems);
    }
}
