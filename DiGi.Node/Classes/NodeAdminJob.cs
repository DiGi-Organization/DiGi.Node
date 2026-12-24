using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One job as the operator sees it (04, operator routes, D92). It holds no input, result, log, progress text or error message, because each of them can quote data.
    /// </summary>
    public class NodeAdminJob : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int userId;

        [JsonInclude, JsonPropertyName(nameof(Email))]
        private readonly string? email;

        [JsonInclude, JsonPropertyName(nameof(PackageName))]
        private readonly string? packageName;

        [JsonInclude, JsonPropertyName(nameof(PackageVersion))]
        private readonly string? packageVersion;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(MachineName))]
        private readonly string? machineName;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeJobStatus status;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(ErrorType))]
        private readonly string? errorType;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(ClaimedAt))]
        private readonly DateTimeOffset? claimedAt;

        [JsonInclude, JsonPropertyName(nameof(StartedAt))]
        private readonly DateTimeOffset? startedAt;

        [JsonInclude, JsonPropertyName(nameof(FinishedAt))]
        private readonly DateTimeOffset? finishedAt;

        [JsonInclude, JsonPropertyName(nameof(WorkflowId))]
        private readonly Guid? workflowId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJob"/> class.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="userId">The users.id of the account that queued the job.</param>
        /// <param name="email">The email of that account.</param>
        /// <param name="packageName">The name of the script.</param>
        /// <param name="packageVersion">The version of the script.</param>
        /// <param name="nodeId">The machine that claimed the job, or else the machine it names.</param>
        /// <param name="machineName">The name of that machine.</param>
        /// <param name="status">The state of the job.</param>
        /// <param name="reason">Why the job is in that state.</param>
        /// <param name="errorType">The type of the error of a failed job.</param>
        /// <param name="createdAt">The time the job was queued.</param>
        /// <param name="claimedAt">The time the job was claimed.</param>
        /// <param name="startedAt">The time the job started.</param>
        /// <param name="finishedAt">The time the job ended.</param>
        /// <param name="workflowId">The workflow the job belongs to.</param>
        public NodeAdminJob(
            Guid id,
            int userId,
            string? email,
            string? packageName,
            string? packageVersion,
            Guid? nodeId,
            string? machineName,
            NodeJobStatus status,
            NodeJobReason reason,
            string? errorType,
            DateTimeOffset? createdAt,
            DateTimeOffset? claimedAt,
            DateTimeOffset? startedAt,
            DateTimeOffset? finishedAt,
            Guid? workflowId)
            : base()
        {
            this.id = id;
            this.userId = userId;
            this.email = email;
            this.packageName = packageName;
            this.packageVersion = packageVersion;
            this.nodeId = nodeId;
            this.machineName = machineName;
            this.status = status;
            this.reason = reason;
            this.errorType = errorType;
            this.createdAt = createdAt;
            this.claimedAt = claimedAt;
            this.startedAt = startedAt;
            this.finishedAt = finishedAt;
            this.workflowId = workflowId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJob"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminJob">The instance to copy, or null for an empty instance.</param>
        public NodeAdminJob(NodeAdminJob? nodeAdminJob)
            : base(nodeAdminJob)
        {
            if (nodeAdminJob is not null)
            {
                id = nodeAdminJob.id;
                userId = nodeAdminJob.userId;
                email = nodeAdminJob.email;
                packageName = nodeAdminJob.packageName;
                packageVersion = nodeAdminJob.packageVersion;
                nodeId = nodeAdminJob.nodeId;
                machineName = nodeAdminJob.machineName;
                status = nodeAdminJob.status;
                reason = nodeAdminJob.reason;
                errorType = nodeAdminJob.errorType;
                createdAt = nodeAdminJob.createdAt;
                claimedAt = nodeAdminJob.claimedAt;
                startedAt = nodeAdminJob.startedAt;
                finishedAt = nodeAdminJob.finishedAt;
                workflowId = nodeAdminJob.workflowId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJob"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminJob(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the users.id of the account that queued the job.
        /// </summary>
        [JsonIgnore]
        public int UserId => userId;

        /// <summary>
        /// Gets the email of that account.
        /// </summary>
        [JsonIgnore]
        public string? Email => email;

        /// <summary>
        /// Gets the name of the script.
        /// </summary>
        [JsonIgnore]
        public string? PackageName => packageName;

        /// <summary>
        /// Gets the version of the script.
        /// </summary>
        [JsonIgnore]
        public string? PackageVersion => packageVersion;

        /// <summary>
        /// Gets the machine that claimed the job, or else the machine it names, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the name of that machine, or null.
        /// </summary>
        [JsonIgnore]
        public string? MachineName => machineName;

        /// <summary>
        /// Gets the state of the job.
        /// </summary>
        [JsonIgnore]
        public NodeJobStatus Status => status;

        /// <summary>
        /// Gets why the job is in that state.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the type of the error of a failed job, or null.
        /// </summary>
        [JsonIgnore]
        public string? ErrorType => errorType;

        /// <summary>
        /// Gets the time the job was queued.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time the job was claimed, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ClaimedAt => claimedAt;

        /// <summary>
        /// Gets the time the job started, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? StartedAt => startedAt;

        /// <summary>
        /// Gets the time the job ended, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? FinishedAt => finishedAt;

        /// <summary>
        /// Gets the workflow the job belongs to, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? WorkflowId => workflowId;
    }
}
