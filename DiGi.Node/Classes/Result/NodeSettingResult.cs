using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The value of a setting that counts for an account, and where it comes from. Stored values are given as stored, so a page can show every level.
    /// </summary>
    public class NodeSettingResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly long value;

        [JsonInclude, JsonPropertyName(nameof(Source))]
        private readonly NodeSettingSource source;

        [JsonInclude, JsonPropertyName(nameof(Allowed))]
        private readonly long allowed;

        [JsonInclude, JsonPropertyName(nameof(PlatformValue))]
        private readonly long? platformValue;

        [JsonInclude, JsonPropertyName(nameof(AccountValue))]
        private readonly long? accountValue;

        [JsonInclude, JsonPropertyName(nameof(UserValue))]
        private readonly long? userValue;

        [JsonInclude, JsonPropertyName(nameof(DefaultValue))]
        private readonly long defaultValue;

        [JsonInclude, JsonPropertyName(nameof(Minimum))]
        private readonly long minimum;

        [JsonInclude, JsonPropertyName(nameof(Maximum))]
        private readonly long maximum;

        [JsonInclude, JsonPropertyName(nameof(UserMinimum))]
        private readonly long? userMinimum;

        [JsonInclude, JsonPropertyName(nameof(IsOutOfRange))]
        private readonly bool isOutOfRange;

        [JsonInclude, JsonPropertyName(nameof(Description))]
        private readonly string? description;

        [JsonInclude, JsonPropertyName(nameof(Unit))]
        private readonly string? unit;

        [JsonInclude, JsonPropertyName(nameof(NodeSettingSources))]
        private readonly List<NodeSettingSource>? nodeSettingSources;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingResult"/> class.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value that counts.</param>
        /// <param name="nodeSettingSource">The level the value comes from; <see cref="NodeSettingSource.Undefined"/> for the default.</param>
        /// <param name="allowed">The value the operator allows the account.</param>
        /// <param name="platformValue">The stored value for everybody.</param>
        /// <param name="accountValue">The stored value of the operator for the account.</param>
        /// <param name="userValue">The stored own value of the account.</param>
        /// <param name="defaultValue">The default.</param>
        /// <param name="minimum">The smallest value.</param>
        /// <param name="maximum">The largest value.</param>
        /// <param name="userMinimum">The smallest own value of a user, or null when it is the minimum.</param>
        /// <param name="isOutOfRange">The answer whether a stored value lies outside its range and was counted as the nearest end; the caller logs it at Error.</param>
        /// <param name="description">What the setting means, in one line.</param>
        /// <param name="unit">The unit of the value.</param>
        /// <param name="nodeSettingSources">The levels a value may be stored at.</param>
        public NodeSettingResult(
            string? key,
            long value,
            NodeSettingSource nodeSettingSource,
            long allowed,
            long? platformValue,
            long? accountValue,
            long? userValue,
            long defaultValue,
            long minimum,
            long maximum,
            long? userMinimum,
            bool isOutOfRange,
            string? description,
            string? unit,
            IEnumerable<NodeSettingSource>? nodeSettingSources)
            : base()
        {
            this.key = key;
            this.value = value;
            source = nodeSettingSource;
            this.allowed = allowed;
            this.platformValue = platformValue;
            this.accountValue = accountValue;
            this.userValue = userValue;
            this.defaultValue = defaultValue;
            this.minimum = minimum;
            this.maximum = maximum;
            this.userMinimum = userMinimum;
            this.isOutOfRange = isOutOfRange;
            this.description = description;
            this.unit = unit;
            this.nodeSettingSources = nodeSettingSources is null ? null : [.. nodeSettingSources];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSettingResult">The instance to copy, or null for an empty instance.</param>
        public NodeSettingResult(NodeSettingResult? nodeSettingResult)
            : base(nodeSettingResult)
        {
            if (nodeSettingResult is not null)
            {
                key = nodeSettingResult.key;
                value = nodeSettingResult.value;
                source = nodeSettingResult.source;
                allowed = nodeSettingResult.allowed;
                platformValue = nodeSettingResult.platformValue;
                accountValue = nodeSettingResult.accountValue;
                userValue = nodeSettingResult.userValue;
                defaultValue = nodeSettingResult.defaultValue;
                minimum = nodeSettingResult.minimum;
                maximum = nodeSettingResult.maximum;
                userMinimum = nodeSettingResult.userMinimum;
                isOutOfRange = nodeSettingResult.isOutOfRange;
                description = nodeSettingResult.description;
                unit = nodeSettingResult.unit;
                nodeSettingSources = nodeSettingResult.nodeSettingSources is null ? null : [.. nodeSettingResult.nodeSettingSources];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSettingResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the value that counts.
        /// </summary>
        [JsonIgnore]
        public long Value => value;

        /// <summary>
        /// Gets the level the value comes from; <see cref="NodeSettingSource.Undefined"/> for the default.
        /// </summary>
        [JsonIgnore]
        public NodeSettingSource Source => source;

        /// <summary>
        /// Gets the value the operator allows the account.
        /// </summary>
        [JsonIgnore]
        public long Allowed => allowed;

        /// <summary>
        /// Gets the stored value for everybody.
        /// </summary>
        [JsonIgnore]
        public long? PlatformValue => platformValue;

        /// <summary>
        /// Gets the stored value of the operator for the account.
        /// </summary>
        [JsonIgnore]
        public long? AccountValue => accountValue;

        /// <summary>
        /// Gets the stored own value of the account.
        /// </summary>
        [JsonIgnore]
        public long? UserValue => userValue;

        /// <summary>
        /// Gets the default.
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
        /// Gets the smallest own value of a user, or null when it is <see cref="Minimum"/>. It may lie below <see cref="Minimum"/>, which limits the values the operator stores.
        /// </summary>
        [JsonIgnore]
        public long? UserMinimum => userMinimum;

        /// <summary>
        /// Gets the answer whether a stored value lies outside its range and was counted as the nearest end; the caller logs it at Error.
        /// </summary>
        [JsonIgnore]
        public bool IsOutOfRange => isOutOfRange;

        /// <summary>
        /// Gets what the setting means, in one line, so a page that lists settings needs no list of its own.
        /// </summary>
        [JsonIgnore]
        public string? Description => description;

        /// <summary>
        /// Gets the unit of the value.
        /// </summary>
        [JsonIgnore]
        public string? Unit => unit;

        /// <summary>
        /// Gets the levels a value may be stored at: <see cref="NodeSettingSource.Platform"/> for everybody, <see cref="NodeSettingSource.Account"/> for one account, <see cref="NodeSettingSource.User"/> by the user.
        /// </summary>
        [JsonIgnore]
        public List<NodeSettingSource>? NodeSettingSources => nodeSettingSources is null ? null : [.. nodeSettingSources];
    }
}
