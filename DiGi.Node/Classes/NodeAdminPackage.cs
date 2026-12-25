using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One node package as the operator sees it (04, operator routes, D92): what tells it apart and whether it is still handed out. It carries nothing of the package itself.
    /// </summary>
    public class NodeAdminPackage : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(Trust))]
        private readonly PackageTrust trust;

        [JsonInclude, JsonPropertyName(nameof(Owner))]
        private readonly NodeUser? owner;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(DisabledAt))]
        private readonly DateTimeOffset? disabledAt;

        [JsonInclude, JsonPropertyName(nameof(StoppedAt))]
        private readonly DateTimeOffset? stoppedAt;

        [JsonInclude, JsonPropertyName(nameof(MemoryLimitMiB))]
        private readonly int? memoryLimitMiB;

        [JsonInclude, JsonPropertyName(nameof(MemoryPeakMiB))]
        private readonly int? memoryPeakMiB;

        [JsonInclude, JsonPropertyName(nameof(MemoryMeasureCount))]
        private readonly int memoryMeasureCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackage"/> class.
        /// </summary>
        /// <param name="id">The package.</param>
        /// <param name="name">The name of the package.</param>
        /// <param name="version">The version of the package.</param>
        /// <param name="sha256">The SHA-256 of the package ZIP.</param>
        /// <param name="trust">Who signed the package.</param>
        /// <param name="owner">The account the package belongs to, or null for a system package.</param>
        /// <param name="createdAt">The time it was published.</param>
        /// <param name="disabledAt">The time it was withdrawn, or null while it is not.</param>
        /// <param name="stoppedAt">The time the operator stopped it, or null when the operator never did.</param>
        /// <param name="memoryLimitMiB">The memory a job of the package may use by its manifest, or null when it is unknown.</param>
        /// <param name="memoryPeakMiB">The 95th percentile of the peak memory of the runs of a system package, or null without a measured run.</param>
        /// <param name="memoryMeasureCount">The runs that percentile is from.</param>
        public NodeAdminPackage(
            Guid id,
            string? name,
            string? version,
            string? sha256,
            PackageTrust trust,
            NodeUser? owner,
            DateTimeOffset? createdAt,
            DateTimeOffset? disabledAt,
            DateTimeOffset? stoppedAt,
            int? memoryLimitMiB = null,
            int? memoryPeakMiB = null,
            int memoryMeasureCount = 0)
            : base()
        {
            this.memoryLimitMiB = memoryLimitMiB;
            this.memoryPeakMiB = memoryPeakMiB;
            this.memoryMeasureCount = memoryMeasureCount;
            this.id = id;
            this.name = name;
            this.version = version;
            this.sha256 = sha256;
            this.trust = trust;
            this.owner = Core.Query.Clone(owner);
            this.createdAt = createdAt;
            this.disabledAt = disabledAt;
            this.stoppedAt = stoppedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackage"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminPackage">The instance to copy, or null for an empty instance.</param>
        public NodeAdminPackage(NodeAdminPackage? nodeAdminPackage)
            : base(nodeAdminPackage)
        {
            if (nodeAdminPackage is not null)
            {
                id = nodeAdminPackage.id;
                name = nodeAdminPackage.name;
                version = nodeAdminPackage.version;
                sha256 = nodeAdminPackage.sha256;
                trust = nodeAdminPackage.trust;
                owner = Core.Query.Clone(nodeAdminPackage.owner);
                createdAt = nodeAdminPackage.createdAt;
                disabledAt = nodeAdminPackage.disabledAt;
                stoppedAt = nodeAdminPackage.stoppedAt;
                memoryLimitMiB = nodeAdminPackage.memoryLimitMiB;
                memoryPeakMiB = nodeAdminPackage.memoryPeakMiB;
                memoryMeasureCount = nodeAdminPackage.memoryMeasureCount;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackage"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminPackage(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the package.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the name of the package.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the package.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the SHA-256 of the package ZIP, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets who signed the package.
        /// </summary>
        [JsonIgnore]
        public PackageTrust Trust => trust;

        /// <summary>
        /// Gets the account the package belongs to, or null for a system package.
        /// </summary>
        [JsonIgnore]
        public NodeUser? Owner => Core.Query.Clone(owner);

        /// <summary>
        /// Gets the time it was published, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time it was withdrawn, or null while it is not. A stopped package is withdrawn too.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? DisabledAt => disabledAt;

        /// <summary>
        /// Gets the time the operator stopped it (04 §5.1), or null when the operator never did.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? StoppedAt => stoppedAt;

        /// <summary>
        /// Gets the memory a job of the package may use by its manifest (<c>limits.memoryMiB</c>), or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public int? MemoryLimitMiB => memoryLimitMiB;

        /// <summary>
        /// Gets the 95th percentile of the peak memory of the runs of a system package, over all accounts, or null without a measured run (25 §2).
        /// </summary>
        [JsonIgnore]
        public int? MemoryPeakMiB => memoryPeakMiB;

        /// <summary>
        /// Gets the number of runs <see cref="MemoryPeakMiB"/> is from.
        /// </summary>
        [JsonIgnore]
        public int MemoryMeasureCount => memoryMeasureCount;
    }
}
