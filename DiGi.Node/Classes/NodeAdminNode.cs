using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One machine as the operator sees it (04, operator routes, D92): who owns it, whether it can be reached, and the mark of a disputed result with its evidence.
    /// </summary>
    public class NodeAdminNode : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Owners))]
        private readonly List<NodeUser>? owners;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeStatus status;

        [JsonInclude, JsonPropertyName(nameof(AppVersion))]
        private readonly string? appVersion;

        [JsonInclude, JsonPropertyName(nameof(LastSeenAt))]
        private readonly DateTimeOffset? lastSeenAt;

        [JsonInclude, JsonPropertyName(nameof(DisputedAt))]
        private readonly DateTimeOffset? disputedAt;

        [JsonInclude, JsonPropertyName(nameof(DisputedJobId))]
        private readonly Guid? disputedJobId;

        [JsonInclude, JsonPropertyName(nameof(DisputeEvidenceJson))]
        private readonly string? disputeEvidenceJson;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNode"/> class.
        /// </summary>
        /// <param name="id">The machine.</param>
        /// <param name="name">The name of the machine.</param>
        /// <param name="owners">The accounts that own the machine.</param>
        /// <param name="status">The derived status of the machine.</param>
        /// <param name="appVersion">The version of the tray application.</param>
        /// <param name="lastSeenAt">The time the machine was last heard from.</param>
        /// <param name="disputedAt">The time the machine was marked as disputed.</param>
        /// <param name="disputedJobId">The job whose result was disputed.</param>
        /// <param name="disputeEvidenceJson">The evidence of the dispute as JSON.</param>
        public NodeAdminNode(
            Guid id,
            string? name,
            IEnumerable<NodeUser>? owners,
            NodeStatus status,
            string? appVersion,
            DateTimeOffset? lastSeenAt,
            DateTimeOffset? disputedAt,
            Guid? disputedJobId,
            string? disputeEvidenceJson)
            : base()
        {
            this.id = id;
            this.name = name;
            this.owners = Core.Query.CloneAndFilterNulls(owners);
            this.status = status;
            this.appVersion = appVersion;
            this.lastSeenAt = lastSeenAt;
            this.disputedAt = disputedAt;
            this.disputedJobId = disputedJobId;
            this.disputeEvidenceJson = disputeEvidenceJson;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNode"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminNode">The instance to copy, or null for an empty instance.</param>
        public NodeAdminNode(NodeAdminNode? nodeAdminNode)
            : base(nodeAdminNode)
        {
            if (nodeAdminNode is not null)
            {
                id = nodeAdminNode.id;
                name = nodeAdminNode.name;
                owners = Core.Query.CloneAndFilterNulls(nodeAdminNode.owners);
                status = nodeAdminNode.status;
                appVersion = nodeAdminNode.appVersion;
                lastSeenAt = nodeAdminNode.lastSeenAt;
                disputedAt = nodeAdminNode.disputedAt;
                disputedJobId = nodeAdminNode.disputedJobId;
                disputeEvidenceJson = nodeAdminNode.disputeEvidenceJson;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNode"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminNode(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the machine.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the name of the machine.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the accounts that own the machine.
        /// </summary>
        [JsonIgnore]
        public List<NodeUser>? Owners => owners;

        /// <summary>
        /// Gets the derived status of the machine.
        /// </summary>
        [JsonIgnore]
        public NodeStatus Status => status;

        /// <summary>
        /// Gets the version of the tray application, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public string? AppVersion => appVersion;

        /// <summary>
        /// Gets the time the machine was last heard from, or null when it never was.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? LastSeenAt => lastSeenAt;

        /// <summary>
        /// Gets the time the machine was marked as disputed, or null without a mark.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? DisputedAt => disputedAt;

        /// <summary>
        /// Gets the job whose result was disputed, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? DisputedJobId => disputedJobId;

        /// <summary>
        /// Gets the evidence of the dispute as JSON: the buildings that differed, the values of the machine and of the server, and the tolerance; null without evidence.
        /// </summary>
        [JsonIgnore]
        public string? DisputeEvidenceJson => disputeEvidenceJson;
    }
}
