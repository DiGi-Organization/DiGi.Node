using DiGi.Node.Enums;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The stored state of one step of a workflow, with the counts over its jobs. The counts are elements, not jobs, except <see cref="ActiveJobCount"/>.
    /// </summary>
    public class NodeWorkflowStepState
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStepState"/> class.
        /// </summary>
        /// <param name="stepId">The id of the step.</param>
        /// <param name="packageSha256">The package of the step.</param>
        /// <param name="nodeWorkflowStepStatus">The status.</param>
        /// <param name="totalCount">The number of its elements, or null before it is known.</param>
        /// <param name="activeJobCount">The number of its jobs that did not end.</param>
        /// <param name="waitingCount">The elements that wait for a machine.</param>
        /// <param name="runningCount">The elements a machine works on.</param>
        /// <param name="succeededCount">The elements that succeeded.</param>
        /// <param name="failedCount">The elements that did not succeed.</param>
        /// <param name="reusedCount">The elements with a result of an earlier run.</param>
        /// <param name="reusedFrom">When the oldest reused result was made, or null.</param>
        public NodeWorkflowStepState(
            string stepId,
            string? packageSha256,
            NodeWorkflowStepStatus nodeWorkflowStepStatus,
            int? totalCount,
            int activeJobCount,
            int waitingCount,
            int runningCount,
            int succeededCount,
            int failedCount,
            int reusedCount,
            DateTimeOffset? reusedFrom)
        {
            StepId = stepId;
            PackageSha256 = packageSha256;
            Status = nodeWorkflowStepStatus;
            TotalCount = totalCount;
            ActiveJobCount = activeJobCount;
            WaitingCount = waitingCount;
            RunningCount = runningCount;
            SucceededCount = succeededCount;
            FailedCount = failedCount;
            ReusedCount = reusedCount;
            ReusedFrom = reusedFrom;
        }

        /// <summary>
        /// Gets the id of the step.
        /// </summary>
        public string StepId { get; }

        /// <summary>
        /// Gets the package of the step.
        /// </summary>
        public string? PackageSha256 { get; }

        /// <summary>
        /// Gets the status.
        /// </summary>
        public NodeWorkflowStepStatus Status { get; }

        /// <summary>
        /// Gets the number of its elements, or null before it is known.
        /// </summary>
        public int? TotalCount { get; }

        /// <summary>
        /// Gets the number of its jobs that did not end.
        /// </summary>
        public int ActiveJobCount { get; }

        /// <summary>
        /// Gets the elements that wait for a machine.
        /// </summary>
        public int WaitingCount { get; }

        /// <summary>
        /// Gets the elements a machine works on.
        /// </summary>
        public int RunningCount { get; }

        /// <summary>
        /// Gets the elements that succeeded.
        /// </summary>
        public int SucceededCount { get; }

        /// <summary>
        /// Gets the elements that did not succeed.
        /// </summary>
        public int FailedCount { get; }

        /// <summary>
        /// Gets the elements with a result of an earlier run.
        /// </summary>
        public int ReusedCount { get; }

        /// <summary>
        /// Gets when the oldest reused result was made, or null.
        /// </summary>
        public DateTimeOffset? ReusedFrom { get; }
    }
}
