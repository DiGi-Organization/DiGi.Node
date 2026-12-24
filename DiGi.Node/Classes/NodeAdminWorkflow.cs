using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One workflow as the operator sees it (04, operator routes, D92). It holds no parameter, input or output.
    /// </summary>
    public class NodeAdminWorkflow : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int userId;

        [JsonInclude, JsonPropertyName(nameof(Email))]
        private readonly string? email;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeWorkflowStatus status;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(FinishedAt))]
        private readonly DateTimeOffset? finishedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminWorkflow"/> class.
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="userId">The users.id of the account that started the workflow.</param>
        /// <param name="email">The email of that account.</param>
        /// <param name="name">The name of the definition.</param>
        /// <param name="version">The version of the definition.</param>
        /// <param name="nodeId">The machine the workflow names.</param>
        /// <param name="machineName">The name of that machine.</param>
        /// <param name="status">The state of the workflow.</param>
        /// <param name="reason">Why the workflow is in that state.</param>
        /// <param name="createdAt">The time the workflow was started.</param>
        /// <param name="finishedAt">The time the workflow ended.</param>
        public NodeAdminWorkflow(
            Guid id,
            int userId,
            string? email,
            string? name,
            string? version,
            Guid? nodeId,
            string? machineName,
            NodeWorkflowStatus status,
            NodeJobReason reason,
            DateTimeOffset? createdAt,
            DateTimeOffset? finishedAt)
            : base()
        {
            this.id = id;
            this.userId = userId;
            this.email = email;
            this.name = name;
            this.version = version;
            this.nodeId = nodeId;
            this.machineName = machineName;
            this.status = status;
            this.reason = reason;
            this.createdAt = createdAt;
            this.finishedAt = finishedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminWorkflow"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminWorkflow">The instance to copy, or null for an empty instance.</param>
        public NodeAdminWorkflow(NodeAdminWorkflow? nodeAdminWorkflow)
            : base(nodeAdminWorkflow)
        {
            if (nodeAdminWorkflow is not null)
            {
                id = nodeAdminWorkflow.id;
                userId = nodeAdminWorkflow.userId;
                email = nodeAdminWorkflow.email;
                name = nodeAdminWorkflow.name;
                version = nodeAdminWorkflow.version;
                nodeId = nodeAdminWorkflow.nodeId;
                machineName = nodeAdminWorkflow.machineName;
                status = nodeAdminWorkflow.status;
                reason = nodeAdminWorkflow.reason;
                createdAt = nodeAdminWorkflow.createdAt;
                finishedAt = nodeAdminWorkflow.finishedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminWorkflow"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminWorkflow(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the workflow.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the users.id of the account that started the workflow.
        /// </summary>
        [JsonIgnore]
        public int UserId => userId;

        /// <summary>
        /// Gets the email of that account.
        /// </summary>
        [JsonIgnore]
        public string? Email => email;

        /// <summary>
        /// Gets the name of the definition.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the definition.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the machine the workflow names, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the name of that machine, or null.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the state of the workflow.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowStatus Status => status;

        /// <summary>
        /// Gets why the workflow is in that state.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the time the workflow was started.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time the workflow ended, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? FinishedAt => finishedAt;
    }
}
