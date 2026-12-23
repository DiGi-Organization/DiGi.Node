using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One named input or output of a step (18 §3.2).
    /// </summary>
    public class PackagePort : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeArtifactKind kind;

        [JsonInclude, JsonPropertyName(nameof(Count))]
        private readonly PackagePortCount count;

        [JsonInclude, JsonPropertyName(nameof(Types))]
        private readonly List<string>? types;

        [JsonInclude, JsonPropertyName(nameof(MediaTypes))]
        private readonly List<string>? mediaTypes;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackagePort"/> class.
        /// </summary>
        /// <param name="name">The name, unique among the inputs or among the outputs of the package.</param>
        /// <param name="nodeArtifactKind">What the artifacts of the port hold.</param>
        /// <param name="packagePortCount">How many objects or files the port takes or gives.</param>
        /// <param name="types">The full names of the types allowed in a port for objects. Null for files; at an input of a server step null allows every type.</param>
        /// <param name="mediaTypes">The media types allowed in a port for files. Null for objects.</param>
        public PackagePort(string? name, NodeArtifactKind nodeArtifactKind, PackagePortCount packagePortCount, IEnumerable<string>? types, IEnumerable<string>? mediaTypes)
            : base()
        {
            this.name = name;
            kind = nodeArtifactKind;
            count = packagePortCount;
            this.types = types is null ? null : [.. types];
            this.mediaTypes = mediaTypes is null ? null : [.. mediaTypes];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackagePort"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packagePort">The instance to copy, or null for an empty instance.</param>
        public PackagePort(PackagePort? packagePort)
            : base(packagePort)
        {
            if (packagePort is not null)
            {
                name = packagePort.name;
                kind = packagePort.kind;
                count = packagePort.count;
                types = packagePort.types is null ? null : [.. packagePort.types];
                mediaTypes = packagePort.mediaTypes is null ? null : [.. packagePort.mediaTypes];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackagePort"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackagePort(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name, unique among the inputs or among the outputs of the package.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets what the artifacts of the port hold.
        /// </summary>
        [JsonIgnore]
        public NodeArtifactKind Kind => kind;

        /// <summary>
        /// Gets how many objects or files the port takes or gives.
        /// </summary>
        [JsonIgnore]
        public PackagePortCount Count => count;

        /// <summary>
        /// Gets the full names of the types allowed in a port for objects. Null for files; at an input of a server step null allows every type.
        /// </summary>
        [JsonIgnore]
        public List<string>? Types => types is null ? null : [.. types];

        /// <summary>
        /// Gets the media types allowed in a port for files. Null for objects.
        /// </summary>
        [JsonIgnore]
        public List<string>? MediaTypes => mediaTypes is null ? null : [.. mediaTypes];
    }
}
