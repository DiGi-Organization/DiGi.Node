using DiGi.Core.Classes;
using DiGi.Node.Classes;
using DiGi.Node.WebAPI.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The operator configuration of a node Web API, read from NodeAdmin.json; it guards the operator routes with an API key and denies access by default.
    /// </summary>
    public class NodeAdminConfiguration : SerializableObject, INodeWebAPISerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Enabled))]
        private readonly bool enabled;

        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(ReleaseKeys))]
        private readonly List<PackageKey>? releaseKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminConfiguration"/> class.
        /// </summary>
        /// <param name="enabled">The value indicating whether the operator routes are open; false denies every operator request.</param>
        /// <param name="key">The secret API key the operator routes expect, or null when no key is configured.</param>
        /// <param name="releaseKeys">The public halves of the release keys that may sign a package published through the operator route (06 §7), or null for none, which refuses every package.</param>
        public NodeAdminConfiguration(bool enabled, string? key, IEnumerable<PackageKey>? releaseKeys = null)
            : base()
        {
            this.enabled = enabled;
            this.key = key;
            this.releaseKeys = Core.Query.CloneAndFilterNulls(releaseKeys);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminConfiguration"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminConfiguration">The instance to copy, or null for an empty instance.</param>
        public NodeAdminConfiguration(NodeAdminConfiguration? nodeAdminConfiguration)
            : base(nodeAdminConfiguration)
        {
            if (nodeAdminConfiguration is not null)
            {
                enabled = nodeAdminConfiguration.enabled;
                key = nodeAdminConfiguration.key;
                releaseKeys = Core.Query.CloneAndFilterNulls(nodeAdminConfiguration.releaseKeys);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminConfiguration"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminConfiguration(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the value indicating whether the operator routes are open; false denies every operator request, it does not open them.
        /// </summary>
        [JsonIgnore]
        public bool Enabled => enabled;

        /// <summary>
        /// Gets the secret API key the operator routes expect.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the public halves of the release keys that may sign a package published through the operator route. They are public, so they sit in the committed file; a package signed by any other key is refused.
        /// </summary>
        [JsonIgnore]
        public List<PackageKey>? ReleaseKeys => Core.Query.CloneAndFilterNulls(releaseKeys);
    }
}
