using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One setting: its key, its default and the range its value may take. The list is code; keys are added, never renamed.
    /// </summary>
    public class NodeSettingDefinition : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(Unit))]
        private readonly string? unit;

        [JsonInclude, JsonPropertyName(nameof(DefaultValue))]
        private readonly long defaultValue;

        [JsonInclude, JsonPropertyName(nameof(Minimum))]
        private readonly long minimum;

        [JsonInclude, JsonPropertyName(nameof(Maximum))]
        private readonly long maximum;

        [JsonInclude, JsonPropertyName(nameof(UserMinimum))]
        private readonly long? userMinimum;

        [JsonInclude, JsonPropertyName(nameof(NodeSettingSources))]
        private readonly List<NodeSettingSource>? nodeSettingSources;

        [JsonInclude, JsonPropertyName(nameof(IsFreeChoice))]
        private readonly bool isFreeChoice;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingDefinition"/> class.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="unit">The unit of the value.</param>
        /// <param name="defaultValue">The value that counts when nobody stored one.</param>
        /// <param name="minimum">The smallest value.</param>
        /// <param name="maximum">The largest value.</param>
        /// <param name="userMinimum">The smallest own value of a user, or null when it is the minimum.</param>
        /// <param name="nodeSettingSources">The levels a value may be stored at; empty for a setting only the person at the machine changes.</param>
        /// <param name="isFreeChoice">The answer whether the own value of a user replaces the allowed one instead of only tightening it.</param>
        public NodeSettingDefinition(
            string? key,
            string? unit,
            long defaultValue,
            long minimum,
            long maximum,
            long? userMinimum,
            IEnumerable<NodeSettingSource>? nodeSettingSources,
            bool isFreeChoice)
            : base()
        {
            this.key = key;
            this.unit = unit;
            this.defaultValue = defaultValue;
            this.minimum = minimum;
            this.maximum = maximum;
            this.userMinimum = userMinimum;
            this.nodeSettingSources = nodeSettingSources is null ? null : [.. nodeSettingSources];
            this.isFreeChoice = isFreeChoice;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingDefinition"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSettingDefinition">The instance to copy, or null for an empty instance.</param>
        public NodeSettingDefinition(NodeSettingDefinition? nodeSettingDefinition)
            : base(nodeSettingDefinition)
        {
            if (nodeSettingDefinition is not null)
            {
                key = nodeSettingDefinition.key;
                unit = nodeSettingDefinition.unit;
                defaultValue = nodeSettingDefinition.defaultValue;
                minimum = nodeSettingDefinition.minimum;
                maximum = nodeSettingDefinition.maximum;
                userMinimum = nodeSettingDefinition.userMinimum;
                nodeSettingSources = nodeSettingDefinition.nodeSettingSources is null ? null : [.. nodeSettingDefinition.nodeSettingSources];
                isFreeChoice = nodeSettingDefinition.isFreeChoice;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingDefinition"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSettingDefinition(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the unit of the value.
        /// </summary>
        [JsonIgnore]
        public string? Unit => unit;

        /// <summary>
        /// Gets the value that counts when nobody stored one.
        /// </summary>
        [JsonIgnore]
        public long DefaultValue => defaultValue;

        /// <summary>
        /// Gets the smallest value.
        /// </summary>
        [JsonIgnore]
        public long Minimum => minimum;

        /// <summary>
        /// Gets the largest value.
        /// </summary>
        [JsonIgnore]
        public long Maximum => maximum;

        /// <summary>
        /// Gets the smallest own value of a user, or null when it is the minimum.
        /// </summary>
        [JsonIgnore]
        public long? UserMinimum => userMinimum;

        /// <summary>
        /// Gets the levels a value may be stored at; empty for a setting only the person at the machine changes.
        /// </summary>
        [JsonIgnore]
        public List<NodeSettingSource>? NodeSettingSources => nodeSettingSources is null ? null : [.. nodeSettingSources];

        /// <summary>
        /// Gets the answer whether the own value of a user replaces the allowed one instead of only tightening it.
        /// </summary>
        [JsonIgnore]
        public bool IsFreeChoice => isFreeChoice;
    }
}
