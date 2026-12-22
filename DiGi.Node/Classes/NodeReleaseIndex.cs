using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a release key signs for a release: the version, the feed of the updater and every file of the full package.
    /// <para>The files are listed one by one because a package rebuilt from a delta has the same files as the released one but is another ZIP, so one hash over the package cannot check it.</para>
    /// </summary>
    public class NodeReleaseIndex : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(ReleasedAt))]
        private readonly DateTimeOffset? releasedAt;

        [JsonInclude, JsonPropertyName(nameof(RuntimeVersion))]
        private readonly string? runtimeVersion;

        [JsonInclude, JsonPropertyName(nameof(Feed))]
        private readonly string? feed;

        [JsonInclude, JsonPropertyName(nameof(Files))]
        private readonly List<PackageFile>? files;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReleaseIndex"/> class.
        /// </summary>
        /// <param name="version">The version of the release.</param>
        /// <param name="releasedAt">The moment of the release.</param>
        /// <param name="runtimeVersion">The version of .NET inside the release.</param>
        /// <param name="feed">The exact text of the feed the packaging tool wrote (<c>releases.stable.json</c>).</param>
        /// <param name="packageFiles">Every file of the full package of this version.</param>
        public NodeReleaseIndex(string? version, DateTimeOffset? releasedAt, string? runtimeVersion, string? feed, IEnumerable<PackageFile>? packageFiles)
            : base()
        {
            this.version = version;
            this.releasedAt = releasedAt;
            this.runtimeVersion = runtimeVersion;
            this.feed = feed;
            files = Core.Query.CloneAndFilterNulls(packageFiles);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReleaseIndex"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeReleaseIndex">The instance to copy, or null for an empty instance.</param>
        public NodeReleaseIndex(NodeReleaseIndex? nodeReleaseIndex)
            : base(nodeReleaseIndex)
        {
            if (nodeReleaseIndex is not null)
            {
                version = nodeReleaseIndex.version;
                releasedAt = nodeReleaseIndex.releasedAt;
                runtimeVersion = nodeReleaseIndex.runtimeVersion;
                feed = nodeReleaseIndex.feed;
                files = Core.Query.CloneAndFilterNulls(nodeReleaseIndex.files);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReleaseIndex"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeReleaseIndex(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the version of the release.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the moment of the release.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ReleasedAt => releasedAt;

        /// <summary>
        /// Gets the version of .NET inside the release.
        /// </summary>
        [JsonIgnore]
        public string? RuntimeVersion => runtimeVersion;

        /// <summary>
        /// Gets the exact text of the feed the packaging tool wrote (<c>releases.stable.json</c>).
        /// </summary>
        [JsonIgnore]
        public string? Feed => feed;

        /// <summary>
        /// Gets every file of the full package of this version.
        /// </summary>
        [JsonIgnore]
        public List<PackageFile>? Files => Core.Query.CloneAndFilterNulls(files);
    }
}
