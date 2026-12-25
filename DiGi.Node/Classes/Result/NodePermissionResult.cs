using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer to whether an AI subject may do something, with the rule that gave it.
    /// </summary>
    public class NodePermissionResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Permission))]
        private readonly NodePermission permission;

        [JsonInclude, JsonPropertyName(nameof(Rule))]
        private readonly NodePermissionRule? rule;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionResult"/> class.
        /// </summary>
        /// <param name="permission">The answer.</param>
        /// <param name="rule">The rule that gave the answer, or null when the mode decided.</param>
        public NodePermissionResult(NodePermission permission, NodePermissionRule? rule)
            : base()
        {
            this.permission = permission;
            this.rule = rule is null ? null : new NodePermissionRule(rule);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionResult"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodePermissionResult">The instance to copy.</param>
        public NodePermissionResult(NodePermissionResult? nodePermissionResult)
            : base(nodePermissionResult)
        {
            if (nodePermissionResult is not null)
            {
                permission = nodePermissionResult.permission;
                rule = nodePermissionResult.rule is null ? null : new NodePermissionRule(nodePermissionResult.rule);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePermissionResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer.
        /// </summary>
        [JsonIgnore]
        public NodePermission Permission => permission;

        /// <summary>
        /// Gets the rule that gave the answer, or null when the mode decided.
        /// </summary>
        [JsonIgnore]
        public NodePermissionRule? Rule => rule is null ? null : new NodePermissionRule(rule);
    }
}
