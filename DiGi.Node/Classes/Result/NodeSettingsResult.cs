using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The settings of an account.
    /// </summary>
    public class NodeSettingsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeSettingResults))]
        private readonly List<NodeSettingResult>? nodeSettingResults;

        [JsonInclude, JsonPropertyName(nameof(NodeSettingUsages))]
        private readonly List<NodeSettingUsage>? nodeSettingUsages;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingsResult"/> class.
        /// </summary>
        /// <param name="nodeSettingResults">The effective values with their ranges.</param>
        /// <param name="nodeSettingUsages">The current use.</param>
        public NodeSettingsResult(IEnumerable<NodeSettingResult>? nodeSettingResults, IEnumerable<NodeSettingUsage>? nodeSettingUsages)
            : base()
        {
            this.nodeSettingResults = Core.Query.CloneAndFilterNulls(nodeSettingResults);
            this.nodeSettingUsages = Core.Query.CloneAndFilterNulls(nodeSettingUsages);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSettingsResult">The instance to copy, or null for an empty instance.</param>
        public NodeSettingsResult(NodeSettingsResult? nodeSettingsResult)
            : base(nodeSettingsResult)
        {
            if (nodeSettingsResult is not null)
            {
                nodeSettingResults = Core.Query.CloneAndFilterNulls(nodeSettingsResult.nodeSettingResults);
                nodeSettingUsages = Core.Query.CloneAndFilterNulls(nodeSettingsResult.nodeSettingUsages);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSettingsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the effective values with their ranges.
        /// </summary>
        [JsonIgnore]
        public List<NodeSettingResult>? NodeSettingResults => Core.Query.CloneAndFilterNulls(nodeSettingResults);

        /// <summary>
        /// Gets the current use.
        /// </summary>
        [JsonIgnore]
        public List<NodeSettingUsage>? NodeSettingUsages => Core.Query.CloneAndFilterNulls(nodeSettingUsages);
    }
}