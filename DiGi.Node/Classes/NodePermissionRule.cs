using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A rule that narrows an action to a script, a machine, or both (DiGi.Node documentation 19 §4).
    /// </summary>
    public class NodePermissionRule : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Action))]
        private readonly NodePermissionAction action;

        [JsonInclude, JsonPropertyName(nameof(PackageName))]
        private readonly string? packageName;

        [JsonInclude, JsonPropertyName(nameof(PackageTrust))]
        private readonly PackageTrust packageTrust;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(Permission))]
        private readonly NodePermission permission;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(CreatedByModel))]
        private readonly string? createdByModel;

        [JsonInclude, JsonPropertyName(nameof(CreatedByModelId))]
        private readonly Guid? createdByModelId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionRule"/> class.
        /// </summary>
        /// <param name="action">The action the rule is about.</param>
        /// <param name="packageName">The name of the script, or null for any script.</param>
        /// <param name="packageTrust">The trust level of the script, which goes with its name; Undefined for any script.</param>
        /// <param name="nodeId">The machine, or null for any machine.</param>
        /// <param name="permission">The answer of the rule.</param>
        /// <param name="createdAt">The moment the rule was made.</param>
        /// <param name="createdByModel">The model whose question made the rule, or null when the user wrote it. It changes nothing about what the rule allows.</param>
        /// <param name="createdByModelId">The identifier of that model when it is the user's own, or null.</param>
        public NodePermissionRule(
            NodePermissionAction action,
            string? packageName,
            PackageTrust packageTrust,
            Guid? nodeId,
            NodePermission permission,
            DateTimeOffset? createdAt,
            string? createdByModel,
            Guid? createdByModelId)
            : base()
        {
            this.action = action;
            this.packageName = packageName;
            this.packageTrust = packageTrust;
            this.nodeId = nodeId;
            this.permission = permission;
            this.createdAt = createdAt;
            this.createdByModel = createdByModel;
            this.createdByModelId = createdByModelId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionRule"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodePermissionRule">The instance to copy.</param>
        public NodePermissionRule(NodePermissionRule? nodePermissionRule)
            : base(nodePermissionRule)
        {
            if (nodePermissionRule is not null)
            {
                action = nodePermissionRule.action;
                packageName = nodePermissionRule.packageName;
                packageTrust = nodePermissionRule.packageTrust;
                nodeId = nodePermissionRule.nodeId;
                permission = nodePermissionRule.permission;
                createdAt = nodePermissionRule.createdAt;
                createdByModel = nodePermissionRule.createdByModel;
                createdByModelId = nodePermissionRule.createdByModelId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionRule"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePermissionRule(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the action the rule is about.
        /// </summary>
        [JsonIgnore]
        public NodePermissionAction Action => action;

        /// <summary>
        /// Gets the name of the script, or null for any script.
        /// </summary>
        [JsonIgnore]
        public string? PackageName => packageName;

        /// <summary>
        /// Gets the trust level of the script, which goes with its name; Undefined for any script.
        /// </summary>
        [JsonIgnore]
        public PackageTrust PackageTrust => packageTrust;

        /// <summary>
        /// Gets the machine, or null for any machine.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the answer of the rule.
        /// </summary>
        [JsonIgnore]
        public NodePermission Permission => permission;

        /// <summary>
        /// Gets the moment the rule was made.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the model whose question made the rule, or null when the user wrote it. It changes nothing about what the rule allows.
        /// </summary>
        [JsonIgnore]
        public string? CreatedByModel => createdByModel;

        /// <summary>
        /// Gets the identifier of that model when it is the user's own, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? CreatedByModelId => createdByModelId;
    }
}
