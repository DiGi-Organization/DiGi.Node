using DiGi.Core.Classes;
using DiGi.Node.WebAPI.Interfaces;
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

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminConfiguration"/> class.
        /// </summary>
        /// <param name="enabled">The value indicating whether the operator routes are open; false denies every operator request.</param>
        /// <param name="key">The secret API key the operator routes expect, or null when no key is configured.</param>
        public NodeAdminConfiguration(bool enabled, string? key)
            : base()
        {
            this.enabled = enabled;
            this.key = key;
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
    }
}