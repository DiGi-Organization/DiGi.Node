using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One job: a package with its input, its state and its result. It carries no token. The status is the stored one.
    /// </summary>
    public class NodeJob : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int userId;

        [JsonInclude, JsonPropertyName(nameof(Email))]
        private readonly string? email;

        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid packageId;

        [JsonInclude, JsonPropertyName(nameof(Execution))]
        private readonly PackageExecution? execution;

        [JsonInclude, JsonPropertyName(nameof(Target))]
        private readonly NodeJobTarget target;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(RequestId))]
        private readonly Guid? requestId;

        [JsonInclude, JsonPropertyName(nameof(ClaimedNodeId))]
        private readonly Guid? claimedNodeId;

        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid? claimId;

        [JsonInclude, JsonPropertyName(nameof(InputJson))]
        private readonly string? inputJson;

        [JsonInclude, JsonPropertyName(nameof(MemoryLimitMiB))]
        private readonly int? memoryLimitMiB;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeJobStatus status;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(ProgressCurrent))]
        private readonly long? progressCurrent;

        [JsonInclude, JsonPropertyName(nameof(ProgressTotal))]
        private readonly long? progressTotal;

        [JsonInclude, JsonPropertyName(nameof(ProgressMessage))]
        private readonly string? progressMessage;

        [JsonInclude, JsonPropertyName(nameof(Attempts))]
        private readonly int attempts;

        [JsonInclude, JsonPropertyName(nameof(CheckpointJson))]
        private readonly string? checkpointJson;

        [JsonInclude, JsonPropertyName(nameof(CheckpointSeq))]
        private readonly int checkpointSeq;

        [JsonInclude, JsonPropertyName(nameof(ResultJson))]
        private readonly string? resultJson;

        [JsonInclude, JsonPropertyName(nameof(ErrorType))]
        private readonly string? errorType;

        [JsonInclude, JsonPropertyName(nameof(ErrorMessage))]
        private readonly string? errorMessage;

        [JsonInclude, JsonPropertyName(nameof(ClaimedAt))]
        private readonly DateTimeOffset? claimedAt;

        [JsonInclude, JsonPropertyName(nameof(InterruptedAt))]
        private readonly DateTimeOffset? interruptedAt;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(StartedAt))]
        private readonly DateTimeOffset? startedAt;

        [JsonInclude, JsonPropertyName(nameof(FinishedAt))]
        private readonly DateTimeOffset? finishedAt;

        [JsonInclude, JsonPropertyName(nameof(FinishedLate))]
        private readonly bool finishedLate;

        [JsonInclude, JsonPropertyName(nameof(CreatedBy))]
        private readonly NodeJobCreator createdBy;

        [JsonInclude, JsonPropertyName(nameof(Permission))]
        private readonly NodeJobPermission? permission;

        [JsonInclude, JsonPropertyName(nameof(Estimate))]
        private readonly NodeRunEstimate? estimate;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJob"/> class.
        /// </summary>
        /// <param name="id">The id of the job.</param>
        /// <param name="userId">The id of the account that created the job.</param>
        /// <param name="email">The display copy of the e-mail address of that account.</param>
        /// <param name="packageId">The id of the package.</param>
        /// <param name="packageExecution">The execution rules of the package, after the caps of the server.</param>
        /// <param name="nodeJobTarget">The machines the job may go to.</param>
        /// <param name="nodeId">The named machine, or null for a wider target.</param>
        /// <param name="requestId">The id the client gave the request, so a repeated request returns the same job.</param>
        /// <param name="claimedNodeId">The machine that holds, or last held, the lease.</param>
        /// <param name="claimId">The id of the current claim.</param>
        /// <param name="inputJson">The input as JSON text.</param>
        /// <param name="memoryLimitMiB">The raised memory limit of this job in MiB, or null for the limit of the package.</param>
        /// <param name="nodeJobStatus">The stored status.</param>
        /// <param name="nodeJobReason">The reason of the last interruption or of the end.</param>
        /// <param name="progressCurrent">The number of finished units.</param>
        /// <param name="progressTotal">The number of all units.</param>
        /// <param name="progressMessage">The last progress message.</param>
        /// <param name="attempts">The number of claims so far.</param>
        /// <param name="checkpointJson">The last checkpoint as JSON text.</param>
        /// <param name="checkpointSeq">The number of the last checkpoint.</param>
        /// <param name="resultJson">The result as JSON text.</param>
        /// <param name="errorType">The type of the error.</param>
        /// <param name="errorMessage">The message of the error.</param>
        /// <param name="claimedAt">The time the lease started or was last renewed.</param>
        /// <param name="interruptedAt">The time of the interruption.</param>
        /// <param name="createdAt">The time the job was created.</param>
        /// <param name="startedAt">The time the worker started.</param>
        /// <param name="finishedAt">The time the job ended.</param>
        /// <param name="finishedLate">The answer whether the result arrived after the job had expired.</param>
        /// <param name="createdBy">Who asked for it.</param>
        /// <param name="permission">What the AI permissions answered, or null.</param>
        /// <param name="estimate">What was estimated before the start, or null.</param>
        public NodeJob(
            Guid id,
            int userId,
            string? email,
            Guid packageId,
            PackageExecution? packageExecution,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            Guid? requestId,
            Guid? claimedNodeId,
            Guid? claimId,
            string? inputJson,
            int? memoryLimitMiB,
            NodeJobStatus nodeJobStatus,
            NodeJobReason nodeJobReason,
            long? progressCurrent,
            long? progressTotal,
            string? progressMessage,
            int attempts,
            string? checkpointJson,
            int checkpointSeq,
            string? resultJson,
            string? errorType,
            string? errorMessage,
            DateTimeOffset? claimedAt,
            DateTimeOffset? interruptedAt,
            DateTimeOffset? createdAt,
            DateTimeOffset? startedAt,
            DateTimeOffset? finishedAt,
            bool finishedLate,
            NodeJobCreator createdBy = NodeJobCreator.Undefined,
            NodeJobPermission? permission = null,
            NodeRunEstimate? estimate = null)
            : base()
        {
            this.estimate = Core.Query.Clone(estimate);
            this.id = id;
            this.userId = userId;
            this.email = email;
            this.packageId = packageId;
            execution = Core.Query.Clone(packageExecution);
            target = nodeJobTarget;
            this.nodeId = nodeId;
            this.requestId = requestId;
            this.claimedNodeId = claimedNodeId;
            this.claimId = claimId;
            this.inputJson = inputJson;
            this.memoryLimitMiB = memoryLimitMiB;
            status = nodeJobStatus;
            reason = nodeJobReason;
            this.progressCurrent = progressCurrent;
            this.progressTotal = progressTotal;
            this.progressMessage = progressMessage;
            this.attempts = attempts;
            this.checkpointJson = checkpointJson;
            this.checkpointSeq = checkpointSeq;
            this.resultJson = resultJson;
            this.errorType = errorType;
            this.errorMessage = errorMessage;
            this.claimedAt = claimedAt;
            this.interruptedAt = interruptedAt;
            this.createdAt = createdAt;
            this.startedAt = startedAt;
            this.finishedAt = finishedAt;
            this.finishedLate = finishedLate;
            this.createdBy = createdBy;
            this.permission = permission is null ? null : new NodeJobPermission(permission);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJob"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJob">The instance to copy, or null for an empty instance.</param>
        public NodeJob(NodeJob? nodeJob)
            : base(nodeJob)
        {
            if (nodeJob is not null)
            {
                id = nodeJob.id;
                userId = nodeJob.userId;
                email = nodeJob.email;
                packageId = nodeJob.packageId;
                execution = Core.Query.Clone(nodeJob.execution);
                target = nodeJob.target;
                nodeId = nodeJob.nodeId;
                requestId = nodeJob.requestId;
                claimedNodeId = nodeJob.claimedNodeId;
                claimId = nodeJob.claimId;
                inputJson = nodeJob.inputJson;
                memoryLimitMiB = nodeJob.memoryLimitMiB;
                status = nodeJob.status;
                reason = nodeJob.reason;
                progressCurrent = nodeJob.progressCurrent;
                progressTotal = nodeJob.progressTotal;
                progressMessage = nodeJob.progressMessage;
                attempts = nodeJob.attempts;
                checkpointJson = nodeJob.checkpointJson;
                checkpointSeq = nodeJob.checkpointSeq;
                resultJson = nodeJob.resultJson;
                errorType = nodeJob.errorType;
                errorMessage = nodeJob.errorMessage;
                claimedAt = nodeJob.claimedAt;
                interruptedAt = nodeJob.interruptedAt;
                createdAt = nodeJob.createdAt;
                startedAt = nodeJob.startedAt;
                finishedAt = nodeJob.finishedAt;
                finishedLate = nodeJob.finishedLate;
                createdBy = nodeJob.createdBy;
                permission = nodeJob.permission is null ? null : new NodeJobPermission(nodeJob.permission);
                estimate = Core.Query.Clone(nodeJob.estimate);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJob"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJob(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets what was estimated before the start, or null.
        /// </summary>
        [JsonIgnore]
        public NodeRunEstimate? Estimate => Core.Query.Clone(estimate);

        /// <summary>
        /// Gets the id of the job.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the id of the account that created the job.
        /// </summary>
        [JsonIgnore]
        public int UserId => userId;

        /// <summary>
        /// Gets the display copy of the e-mail address of that account.
        /// </summary>
        [JsonIgnore]
        public string? Email => email;

        /// <summary>
        /// Gets the id of the package.
        /// </summary>
        [JsonIgnore]
        public Guid PackageId => packageId;

        /// <summary>
        /// Gets the execution rules of the package, after the caps of the server.
        /// </summary>
        [JsonIgnore]
        public PackageExecution? Execution => Core.Query.Clone(execution);

        /// <summary>
        /// Gets the machines the job may go to.
        /// </summary>
        [JsonIgnore]
        public NodeJobTarget Target => target;

        /// <summary>
        /// Gets the named machine, or null for a wider target.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the id the client gave the request, so a repeated request returns the same job.
        /// </summary>
        [JsonIgnore]
        public Guid? RequestId => requestId;

        /// <summary>
        /// Gets the machine that holds, or last held, the lease.
        /// </summary>
        [JsonIgnore]
        public Guid? ClaimedNodeId => claimedNodeId;

        /// <summary>
        /// Gets the id of the current claim.
        /// </summary>
        [JsonIgnore]
        public Guid? ClaimId => claimId;

        /// <summary>
        /// Gets the input as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? InputJson => inputJson;

        /// <summary>
        /// Gets the raised memory limit of this job in MiB, or null for the limit of the package.
        /// </summary>
        [JsonIgnore]
        public int? MemoryLimitMiB => memoryLimitMiB;

        /// <summary>
        /// Gets the stored status.
        /// </summary>
        [JsonIgnore]
        public NodeJobStatus Status => status;

        /// <summary>
        /// Gets the reason of the last interruption or of the end.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the number of finished units.
        /// </summary>
        [JsonIgnore]
        public long? ProgressCurrent => progressCurrent;

        /// <summary>
        /// Gets the number of all units.
        /// </summary>
        [JsonIgnore]
        public long? ProgressTotal => progressTotal;

        /// <summary>
        /// Gets the last progress message.
        /// </summary>
        [JsonIgnore]
        public string? ProgressMessage => progressMessage;

        /// <summary>
        /// Gets the number of claims so far.
        /// </summary>
        [JsonIgnore]
        public int Attempts => attempts;

        /// <summary>
        /// Gets the last checkpoint as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? CheckpointJson => checkpointJson;

        /// <summary>
        /// Gets the number of the last checkpoint.
        /// </summary>
        [JsonIgnore]
        public int CheckpointSeq => checkpointSeq;

        /// <summary>
        /// Gets the result as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? ResultJson => resultJson;

        /// <summary>
        /// Gets the type of the error.
        /// </summary>
        [JsonIgnore]
        public string? ErrorType => errorType;

        /// <summary>
        /// Gets the message of the error.
        /// </summary>
        [JsonIgnore]
        public string? ErrorMessage => errorMessage;

        /// <summary>
        /// Gets the time the lease started or was last renewed.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ClaimedAt => claimedAt;

        /// <summary>
        /// Gets the time of the interruption.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? InterruptedAt => interruptedAt;

        /// <summary>
        /// Gets the time the job was created.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time the worker started.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? StartedAt => startedAt;

        /// <summary>
        /// Gets the time the job ended.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? FinishedAt => finishedAt;

        /// <summary>
        /// Gets the answer whether the result arrived after the job had expired.
        /// </summary>
        [JsonIgnore]
        public bool FinishedLate => finishedLate;

        /// <summary>
        /// Gets who asked for it: the user, the AI Assistant or an access token.
        /// </summary>
        [JsonIgnore]
        public NodeJobCreator CreatedBy => createdBy;

        /// <summary>
        /// Gets what the AI permissions answered, or null for a request of the user.
        /// </summary>
        [JsonIgnore]
        public NodeJobPermission? Permission => permission is null ? null : new NodeJobPermission(permission);
    }
}
