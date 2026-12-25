using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What one AI subject may do: the mode, the choices of the mode Custom, the rules and the limits.
    /// </summary>
    public class NodePermissionSettings : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Mode))]
        private readonly NodePermissionMode mode;

        [JsonInclude, JsonPropertyName(nameof(Choices))]
        private readonly List<NodePermissionChoice>? choices;

        [JsonInclude, JsonPropertyName(nameof(Rules))]
        private readonly List<NodePermissionRule>? rules;

        [JsonInclude, JsonPropertyName(nameof(Limits))]
        private readonly NodePermissionLimits? limits;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionSettings"/> class.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <param name="choices">The answers of the mode Custom; an action without one keeps the default of Ask me.</param>
        /// <param name="rules">The rules, at most 50.</param>
        /// <param name="limits">The changed limits, or null for the defaults.</param>
        public NodePermissionSettings(NodePermissionMode mode, IEnumerable<NodePermissionChoice>? choices, IEnumerable<NodePermissionRule>? rules, NodePermissionLimits? limits)
            : base()
        {
            this.mode = mode;
            this.choices = Core.Query.CloneAndFilterNulls(choices);
            this.rules = Core.Query.CloneAndFilterNulls(rules);
            this.limits = limits is null ? null : new NodePermissionLimits(limits);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionSettings"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodePermissionSettings">The instance to copy.</param>
        public NodePermissionSettings(NodePermissionSettings? nodePermissionSettings)
            : base(nodePermissionSettings)
        {
            if (nodePermissionSettings is not null)
            {
                mode = nodePermissionSettings.mode;
                choices = Core.Query.CloneAndFilterNulls(nodePermissionSettings.choices);
                rules = Core.Query.CloneAndFilterNulls(nodePermissionSettings.rules);
                limits = nodePermissionSettings.limits is null ? null : new NodePermissionLimits(nodePermissionSettings.limits);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionSettings"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePermissionSettings(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the mode.
        /// </summary>
        [JsonIgnore]
        public NodePermissionMode Mode => mode;

        /// <summary>
        /// Gets the answers of the mode Custom; an action without one keeps the default of Ask me.
        /// </summary>
        [JsonIgnore]
        public List<NodePermissionChoice>? Choices => Core.Query.CloneAndFilterNulls(choices);

        /// <summary>
        /// Gets the rules, at most 50.
        /// </summary>
        [JsonIgnore]
        public List<NodePermissionRule>? Rules => Core.Query.CloneAndFilterNulls(rules);

        /// <summary>
        /// Gets the changed limits, or null for the defaults.
        /// </summary>
        [JsonIgnore]
        public NodePermissionLimits? Limits => limits is null ? null : new NodePermissionLimits(limits);
    }
}
