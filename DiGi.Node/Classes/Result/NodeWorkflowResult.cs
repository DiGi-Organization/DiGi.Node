using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One workflow of the caller.
    /// </summary>
    public class NodeWorkflowResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeWorkflowStatus status;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(Target))]
        private readonly NodeJobTarget target;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(StepCount))]
        private readonly int stepCount;

        [JsonInclude, JsonPropertyName(nameof(EndedStepCount))]
        private readonly int endedStepCount;

        [JsonInclude, JsonPropertyName(nameof(FailedCount))]
        private readonly int failedCount;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset createdAt;

        [JsonInclude, JsonPropertyName(nameof(FinishedAt))]
        private readonly DateTimeOffset? finishedAt;

        [JsonInclude, JsonPropertyName(nameof(CreatedBy))]
        private readonly NodeJobCreator createdBy;

        [JsonInclude, JsonPropertyName(nameof(Permission))]
        private readonly NodeJobPermission? permission;

        [JsonInclude, JsonPropertyName(nameof(IsTrial))]
        private readonly bool isTrial;

        [JsonInclude, JsonPropertyName(nameof(Estimate))]
        private readonly NodeRunEstimate? estimate;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowResult"/> class.
        /// </summary>
        /// <param name="id">The id of the workflow.</param>
        /// <param name="name">The name of the workflow.</param>
        /// <param name="version">The version of the workflow.</param>
        /// <param name="nodeWorkflowStatus">The status of the workflow.</param>
        /// <param name="nodeJobReason">Why it ended.</param>
        /// <param name="nodeJobTarget">Which machines may run its jobs.</param>
        /// <param name="nodeId">The machine, when the target is one machine.</param>
        /// <param name="stepCount">The number of its steps.</param>
        /// <param name="endedStepCount">The number of its steps that ended.</param>
        /// <param name="failedCount">The number of elements that failed. A workflow that succeeded with some has a warning.</param>
        /// <param name="createdAt">When it was started.</param>
        /// <param name="finishedAt">When it ended, or null while it runs.</param>
        /// <param name="createdBy">Who asked for it.</param>
        /// <param name="permission">What the AI permissions answered, or null.</param>
        /// <param name="isTrial">True for a trial run.</param>
        /// <param name="estimate">What was estimated before the start, or null.</param>
        public NodeWorkflowResult(
            Guid id,
            string? name,
            string? version,
            NodeWorkflowStatus nodeWorkflowStatus,
            NodeJobReason nodeJobReason,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            int stepCount,
            int endedStepCount,
            int failedCount,
            DateTimeOffset createdAt,
            DateTimeOffset? finishedAt,
            NodeJobCreator createdBy = NodeJobCreator.Undefined,
            NodeJobPermission? permission = null,
            bool isTrial = false,
            NodeRunEstimate? estimate = null)
            : base()
        {
            this.isTrial = isTrial;
            this.estimate = Core.Query.Clone(estimate);
            this.id = id;
            this.name = name;
            this.version = version;
            status = nodeWorkflowStatus;
            reason = nodeJobReason;
            target = nodeJobTarget;
            this.nodeId = nodeId;
            this.stepCount = stepCount;
            this.endedStepCount = endedStepCount;
            this.failedCount = failedCount;
            this.createdAt = createdAt;
            this.finishedAt = finishedAt;
            this.createdBy = createdBy;
            this.permission = permission is null ? null : new NodeJobPermission(permission);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowResult(NodeWorkflowResult? nodeWorkflowResult)
            : base(nodeWorkflowResult)
        {
            if (nodeWorkflowResult is not null)
            {
                id = nodeWorkflowResult.id;
                name = nodeWorkflowResult.name;
                version = nodeWorkflowResult.version;
                status = nodeWorkflowResult.status;
                reason = nodeWorkflowResult.reason;
                target = nodeWorkflowResult.target;
                nodeId = nodeWorkflowResult.nodeId;
                stepCount = nodeWorkflowResult.stepCount;
                endedStepCount = nodeWorkflowResult.endedStepCount;
                failedCount = nodeWorkflowResult.failedCount;
                createdAt = nodeWorkflowResult.createdAt;
                finishedAt = nodeWorkflowResult.finishedAt;
                createdBy = nodeWorkflowResult.createdBy;
                permission = nodeWorkflowResult.permission is null ? null : new NodeJobPermission(nodeWorkflowResult.permission);
                isTrial = nodeWorkflowResult.isTrial;
                estimate = Core.Query.Clone(nodeWorkflowResult.estimate);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the workflow.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the name of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the status of the workflow.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowStatus Status => status;

        /// <summary>
        /// Gets why it ended.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets which machines may run its jobs.
        /// </summary>
        [JsonIgnore]
        public NodeJobTarget Target => target;

        /// <summary>
        /// Gets the machine, when the target is one machine.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the number of its steps.
        /// </summary>
        [JsonIgnore]
        public int StepCount => stepCount;

        /// <summary>
        /// Gets the number of its steps that ended.
        /// </summary>
        [JsonIgnore]
        public int EndedStepCount => endedStepCount;

        /// <summary>
        /// Gets the number of elements that failed. A workflow that succeeded with some has a warning.
        /// </summary>
        [JsonIgnore]
        public int FailedCount => failedCount;

        /// <summary>
        /// Gets when it was started.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset CreatedAt => createdAt;

        /// <summary>
        /// Gets when it ended, or null while it runs.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? FinishedAt => finishedAt;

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

        /// <summary>
        /// Gets whether it is a trial run: a few elements, and nothing written to shared data.
        /// </summary>
        [JsonIgnore]
        public bool IsTrial => isTrial;

        /// <summary>
        /// Gets what was estimated before the start, or null.
        /// </summary>
        [JsonIgnore]
        public NodeRunEstimate? Estimate => Core.Query.Clone(estimate);
    }
}
