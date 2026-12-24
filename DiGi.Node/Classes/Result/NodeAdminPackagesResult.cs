using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The node packages of the service as the operator sees them.
    /// </summary>
    public class NodeAdminPackagesResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeAdminPackages))]
        private readonly List<NodeAdminPackage>? nodeAdminPackages;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackagesResult"/> class.
        /// </summary>
        /// <param name="nodeAdminPackages">The packages.</param>
        public NodeAdminPackagesResult(IEnumerable<NodeAdminPackage>? nodeAdminPackages)
            : base()
        {
            this.nodeAdminPackages = Core.Query.CloneAndFilterNulls(nodeAdminPackages);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackagesResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminPackagesResult">The instance to copy, or null for an empty instance.</param>
        public NodeAdminPackagesResult(NodeAdminPackagesResult? nodeAdminPackagesResult)
            : base(nodeAdminPackagesResult)
        {
            if (nodeAdminPackagesResult is not null)
            {
                nodeAdminPackages = Core.Query.CloneAndFilterNulls(nodeAdminPackagesResult.nodeAdminPackages);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackagesResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminPackagesResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the packages.
        /// </summary>
        [JsonIgnore]
        public List<NodeAdminPackage>? NodeAdminPackages => nodeAdminPackages;
    }
}
