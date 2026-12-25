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
    /// One step of a workflow with the counts of its elements. A step without a map has one element.
    /// </summary>
    public class NodeWorkflowStepResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(StepId))]
        private readonly string? stepId;

        [JsonInclude, JsonPropertyName(nameof(PackageName))]
        private readonly string? packageName;

        [JsonInclude, JsonPropertyName(nameof(PackageVersion))]
        private readonly string? packageVersion;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeWorkflowStepStatus status;

        [JsonInclude, JsonPropertyName(nameof(TotalCount))]
        private readonly int? totalCount;

        [JsonInclude, JsonPropertyName(nameof(WaitingCount))]
        private readonly int waitingCount;

        [JsonInclude, JsonPropertyName(nameof(RunningCount))]
        private readonly int runningCount;

        [JsonInclude, JsonPropertyName(nameof(SucceededCount))]
        private readonly int succeededCount;

        [JsonInclude, JsonPropertyName(nameof(FailedCount))]
        private readonly int failedCount;

        [JsonInclude, JsonPropertyName(nameof(ReusedCount))]
        private readonly int reusedCount;

        [JsonInclude, JsonPropertyName(nameof(ReusedFrom))]
        private readonly DateTimeOffset? reusedFrom;

        [JsonInclude, JsonPropertyName(nameof(Failures))]
        private readonly List<NodeWorkflowFailureResult>? failures;

        [JsonInclude, JsonPropertyName(nameof(Report))]
        private readonly NodeServerStepReport? report;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStepResult"/> class.
        /// </summary>
        /// <param name="stepId">The id of the step.</param>
        /// <param name="packageName">The name of its package.</param>
        /// <param name="packageVersion">The version of its package.</param>
        /// <param name="nodeWorkflowStepStatus">The status of the step.</param>
        /// <param name="totalCount">The number of its elements, or null before it is known.</param>
        /// <param name="waitingCount">The number of elements that wait for a machine.</param>
        /// <param name="runningCount">The number of elements a machine works on.</param>
        /// <param name="succeededCount">The number of elements that succeeded.</param>
        /// <param name="failedCount">The number of elements that did not succeed.</param>
        /// <param name="reusedCount">The number of elements whose result an earlier run had made already.</param>
        /// <param name="reusedFrom">When the oldest of the reused results was made, or null.</param>
        /// <param name="failures">The jobs that did not succeed, at most 200.</param>
        /// <param name="nodeServerStepReport">What a step that the server ran did with what the machines sent, or null.</param>
        public NodeWorkflowStepResult(
            string? stepId,
            string? packageName,
            string? packageVersion,
            NodeWorkflowStepStatus nodeWorkflowStepStatus,
            int? totalCount,
            int waitingCount,
            int runningCount,
            int succeededCount,
            int failedCount,
            int reusedCount,
            DateTimeOffset? reusedFrom,
            IEnumerable<NodeWorkflowFailureResult>? failures,
            NodeServerStepReport? nodeServerStepReport = null)
            : base()
        {
            this.stepId = stepId;
            this.packageName = packageName;
            this.packageVersion = packageVersion;
            status = nodeWorkflowStepStatus;
            this.totalCount = totalCount;
            this.waitingCount = waitingCount;
            this.runningCount = runningCount;
            this.succeededCount = succeededCount;
            this.failedCount = failedCount;
            this.reusedCount = reusedCount;
            this.reusedFrom = reusedFrom;
            this.failures = Core.Query.CloneAndFilterNulls(failures);
            report = nodeServerStepReport is null ? null : new NodeServerStepReport(nodeServerStepReport);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStepResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowStepResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowStepResult(NodeWorkflowStepResult? nodeWorkflowStepResult)
            : base(nodeWorkflowStepResult)
        {
            if (nodeWorkflowStepResult is not null)
            {
                stepId = nodeWorkflowStepResult.stepId;
                packageName = nodeWorkflowStepResult.packageName;
                packageVersion = nodeWorkflowStepResult.packageVersion;
                status = nodeWorkflowStepResult.status;
                totalCount = nodeWorkflowStepResult.totalCount;
                waitingCount = nodeWorkflowStepResult.waitingCount;
                runningCount = nodeWorkflowStepResult.runningCount;
                succeededCount = nodeWorkflowStepResult.succeededCount;
                failedCount = nodeWorkflowStepResult.failedCount;
                reusedCount = nodeWorkflowStepResult.reusedCount;
                reusedFrom = nodeWorkflowStepResult.reusedFrom;
                failures = Core.Query.CloneAndFilterNulls(nodeWorkflowStepResult.failures);
                report = nodeWorkflowStepResult.report is null ? null : new NodeServerStepReport(nodeWorkflowStepResult.report);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStepResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowStepResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the step.
        /// </summary>
        [JsonIgnore]
        public string? StepId => stepId;

        /// <summary>
        /// Gets the name of its package.
        /// </summary>
        [JsonIgnore]
        public string? PackageName => packageName;

        /// <summary>
        /// Gets the version of its package.
        /// </summary>
        [JsonIgnore]
        public string? PackageVersion => packageVersion;

        /// <summary>
        /// Gets the status of the step.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowStepStatus Status => status;

        /// <summary>
        /// Gets the number of its elements, or null before it is known.
        /// </summary>
        [JsonIgnore]
        public int? TotalCount => totalCount;

        /// <summary>
        /// Gets the number of elements that wait for a machine.
        /// </summary>
        [JsonIgnore]
        public int WaitingCount => waitingCount;

        /// <summary>
        /// Gets the number of elements a machine works on.
        /// </summary>
        [JsonIgnore]
        public int RunningCount => runningCount;

        /// <summary>
        /// Gets the number of elements that succeeded.
        /// </summary>
        [JsonIgnore]
        public int SucceededCount => succeededCount;

        /// <summary>
        /// Gets the number of elements that did not succeed.
        /// </summary>
        [JsonIgnore]
        public int FailedCount => failedCount;

        /// <summary>
        /// Gets the number of elements whose result an earlier run had made already.
        /// </summary>
        [JsonIgnore]
        public int ReusedCount => reusedCount;

        /// <summary>
        /// Gets when the oldest of the reused results was made, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ReusedFrom => reusedFrom;

        /// <summary>
        /// Gets the jobs that did not succeed, at most 200.
        /// </summary>
        [JsonIgnore]
        public List<NodeWorkflowFailureResult>? Failures => Core.Query.CloneAndFilterNulls(failures);

        /// <summary>
        /// Gets what a step that the server ran did with what the machines sent, or null when it told nothing.
        /// </summary>
        [JsonIgnore]
        public NodeServerStepReport? Report => report is null ? null : new NodeServerStepReport(report);
    }
}
