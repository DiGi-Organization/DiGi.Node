using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The packages a user can run.
    /// </summary>
    public class NodePackagesResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodePackages))]
        private readonly List<NodePackage>? nodePackages;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagesResult"/> class.
        /// </summary>
        /// <param name="nodePackages">The packages.</param>
        public NodePackagesResult(IEnumerable<NodePackage>? nodePackages)
            : base()
        {
            this.nodePackages = Core.Query.CloneAndFilterNulls(nodePackages);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagesResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackagesResult">The instance to copy, or null for an empty instance.</param>
        public NodePackagesResult(NodePackagesResult? nodePackagesResult)
            : base(nodePackagesResult)
        {
            if (nodePackagesResult is not null)
            {
                nodePackages = Core.Query.CloneAndFilterNulls(nodePackagesResult.nodePackages);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagesResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackagesResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the packages.
        /// </summary>
        [JsonIgnore]
        public List<NodePackage>? NodePackages => Core.Query.CloneAndFilterNulls(nodePackages);
    }
}