using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Whether one package can run on a machine.
    /// </summary>
    public class NodePackageFit : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid packageId;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(Fit))]
        private readonly NodeFitResult? fit;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageFit"/> class.
        /// </summary>
        /// <param name="packageId">The id of the package.</param>
        /// <param name="name">The name of the package, or null when it is unknown.</param>
        /// <param name="version">The version of the package, or null when it is unknown.</param>
        /// <param name="fit">The verdict and the reasons, or null when they are unknown.</param>
        public NodePackageFit(Guid packageId, string? name, string? version, NodeFitResult? fit)
            : base()
        {
            this.packageId = packageId;
            this.name = name;
            this.version = version;
            this.fit = Core.Query.Clone(fit);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageFit"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackageFit">The instance to copy, or null for an empty instance.</param>
        public NodePackageFit(NodePackageFit? nodePackageFit)
            : base(nodePackageFit)
        {
            if (nodePackageFit is not null)
            {
                packageId = nodePackageFit.packageId;
                name = nodePackageFit.name;
                version = nodePackageFit.version;
                fit = Core.Query.Clone(nodePackageFit.fit);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageFit"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackageFit(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the package.
        /// </summary>
        [JsonIgnore]
        public Guid PackageId => packageId;

        /// <summary>
        /// Gets the name of the package, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the package, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the verdict and the reasons, or null when they are unknown.
        /// </summary>
        [JsonIgnore]
        public NodeFitResult? Fit => Core.Query.Clone(fit);
    }
}