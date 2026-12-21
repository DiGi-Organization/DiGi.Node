using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Sets a setting by the operator, for everybody or for one account.
    /// </summary>
    public class NodeAdminSettingRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int? userId;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly long? value;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly string? reason;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminSettingRequest"/> class.
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="userId">The account the setting is set for, or null for everybody.</param>
        /// <param name="value">The value of the setting, or null to reset it.</param>
        /// <param name="reason">Why the operator changes the setting.</param>
        public NodeAdminSettingRequest(string? key, int? userId, long? value, string? reason)
            : base()
        {
            this.key = key;
            this.userId = userId;
            this.value = value;
            this.reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminSettingRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminSettingRequest">The instance to copy, or null for an empty instance.</param>
        public NodeAdminSettingRequest(NodeAdminSettingRequest? nodeAdminSettingRequest)
            : base(nodeAdminSettingRequest)
        {
            if (nodeAdminSettingRequest is not null)
            {
                key = nodeAdminSettingRequest.key;
                userId = nodeAdminSettingRequest.userId;
                value = nodeAdminSettingRequest.value;
                reason = nodeAdminSettingRequest.reason;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminSettingRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminSettingRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the key of the setting.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the account the setting is set for, or null for everybody.
        /// </summary>
        [JsonIgnore]
        public int? UserId => userId;

        /// <summary>
        /// Gets the value of the setting, or null to reset it.
        /// </summary>
        [JsonIgnore]
        public long? Value => value;

        /// <summary>
        /// Gets why the operator changes the setting.
        /// </summary>
        [JsonIgnore]
        public string? Reason => reason;
    }
}