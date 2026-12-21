using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Sets a setting of the caller.
    /// </summary>
    public class NodeUserSettingRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly long? value;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserSettingRequest"/> class.
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="value">The value of the setting, or null to reset it.</param>
        public NodeUserSettingRequest(string? key, long? value)
            : base()
        {
            this.key = key;
            this.value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserSettingRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeUserSettingRequest">The instance to copy, or null for an empty instance.</param>
        public NodeUserSettingRequest(NodeUserSettingRequest? nodeUserSettingRequest)
            : base(nodeUserSettingRequest)
        {
            if (nodeUserSettingRequest is not null)
            {
                key = nodeUserSettingRequest.key;
                value = nodeUserSettingRequest.value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserSettingRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeUserSettingRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the key of the setting.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the value of the setting, or null to reset it.
        /// </summary>
        [JsonIgnore]
        public long? Value => value;
    }
}