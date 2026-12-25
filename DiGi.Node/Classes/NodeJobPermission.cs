using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What the AI permissions answered for a job or a workflow a model asked for, stored with it (DiGi.Node documentation 19 §7).
    /// </summary>
    public class NodeJobPermission : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Permission))]
        private readonly NodePermission permission;

        [JsonInclude, JsonPropertyName(nameof(Rule))]
        private readonly NodePermissionRule? rule;

        [JsonInclude, JsonPropertyName(nameof(SharedData))]
        private readonly bool sharedData;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly string? reason;

        [JsonInclude, JsonPropertyName(nameof(TokenName))]
        private readonly string? tokenName;

        [JsonInclude, JsonPropertyName(nameof(AllowedBy))]
        private readonly string? allowedBy;

        [JsonInclude, JsonPropertyName(nameof(Approved))]
        private readonly bool approved;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobPermission"/> class.
        /// </summary>
        /// <param name="permission">The answer when the request was made.</param>
        /// <param name="rule">The rule that gave the answer, or null when the mode decided.</param>
        /// <param name="sharedData">Whether the run may change shared data.</param>
        /// <param name="reason">The model's own words on why it asks, at most 300 characters.</param>
        /// <param name="tokenName">The name of the access token that asked, or null.</param>
        /// <param name="allowedBy">What allowed the run without asking, in words, or null.</param>
        /// <param name="approved">Whether the user answered Run.</param>
        public NodeJobPermission(NodePermission permission, NodePermissionRule? rule, bool sharedData, string? reason, string? tokenName, string? allowedBy, bool approved)
            : base()
        {
            this.permission = permission;
            this.rule = rule is null ? null : new NodePermissionRule(rule);
            this.sharedData = sharedData;
            this.reason = reason;
            this.tokenName = tokenName;
            this.allowedBy = allowedBy;
            this.approved = approved;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobPermission"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeJobPermission">The instance to copy.</param>
        public NodeJobPermission(NodeJobPermission? nodeJobPermission)
            : base(nodeJobPermission)
        {
            if (nodeJobPermission is not null)
            {
                permission = nodeJobPermission.permission;
                rule = nodeJobPermission.rule is null ? null : new NodePermissionRule(nodeJobPermission.rule);
                sharedData = nodeJobPermission.sharedData;
                reason = nodeJobPermission.reason;
                tokenName = nodeJobPermission.tokenName;
                allowedBy = nodeJobPermission.allowedBy;
                approved = nodeJobPermission.approved;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobPermission"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobPermission(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer when the request was made.
        /// </summary>
        [JsonIgnore]
        public NodePermission Permission => permission;

        /// <summary>
        /// Gets the rule that gave the answer, or null when the mode decided.
        /// </summary>
        [JsonIgnore]
        public NodePermissionRule? Rule => rule is null ? null : new NodePermissionRule(rule);

        /// <summary>
        /// Gets whether the run may change shared data.
        /// </summary>
        [JsonIgnore]
        public bool SharedData => sharedData;

        /// <summary>
        /// Gets the model's own words on why it asks, at most 300 characters.
        /// </summary>
        [JsonIgnore]
        public string? Reason => reason;

        /// <summary>
        /// Gets the name of the access token that asked, or null.
        /// </summary>
        [JsonIgnore]
        public string? TokenName => tokenName;

        /// <summary>
        /// Gets what allowed the run without asking, in words, or null.
        /// </summary>
        [JsonIgnore]
        public string? AllowedBy => allowedBy;

        /// <summary>
        /// Gets whether the user answered Run.
        /// </summary>
        [JsonIgnore]
        public bool Approved => approved;
    }
}
