using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// How much of a limit an account uses now.
    /// </summary>
    public class NodeSettingUsage : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly long value;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingUsage"/> class.
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="value">The current use.</param>
        public NodeSettingUsage(string? key, long value)
            : base()
        {
            this.key = key;
            this.value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingUsage"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSettingUsage">The instance to copy, or null for an empty instance.</param>
        public NodeSettingUsage(NodeSettingUsage? nodeSettingUsage)
            : base(nodeSettingUsage)
        {
            if (nodeSettingUsage is not null)
            {
                key = nodeSettingUsage.key;
                value = nodeSettingUsage.value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingUsage"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSettingUsage(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the key of the setting.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the current use.
        /// </summary>
        [JsonIgnore]
        public long Value => value;
    }
}