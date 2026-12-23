using DiGi.Node.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What a look at a workflow changed.
    /// </summary>
    public class NodeWorkflowAdvanceResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowAdvanceResult"/> class.
        /// </summary>
        /// <param name="nodeWorkflowStatus">The status of the workflow, or Undefined when nothing could be done.</param>
        /// <param name="nodeJobReason">Why it ended.</param>
        /// <param name="jobCount">The number of jobs that now wait for a machine.</param>
        /// <param name="nodeIds">The machines whose jobs were cancelled.</param>
        /// <param name="collectionSha256">The collection to take apart before the next look, or null.</param>
        /// <param name="hasHeadStart">True when one machine may take the new job before the others.</param>
        public NodeWorkflowAdvanceResult(NodeWorkflowStatus nodeWorkflowStatus, NodeJobReason nodeJobReason = NodeJobReason.Undefined, int jobCount = 0, IReadOnlyList<Guid>? nodeIds = null, string? collectionSha256 = null, bool hasHeadStart = false)
        {
            Status = nodeWorkflowStatus;
            Reason = nodeJobReason;
            JobCount = jobCount;
            NodeIds = nodeIds ?? [];
            CollectionSha256 = collectionSha256;
            HasHeadStart = hasHeadStart;
        }

        /// <summary>
        /// Gets the status of the workflow, or Undefined when nothing could be done.
        /// </summary>
        public NodeWorkflowStatus Status { get; }

        /// <summary>
        /// Gets why it ended.
        /// </summary>
        public NodeJobReason Reason { get; }

        /// <summary>
        /// Gets the number of jobs that now wait for a machine.
        /// </summary>
        public int JobCount { get; }

        /// <summary>
        /// Gets the machines whose jobs were cancelled.
        /// </summary>
        public IReadOnlyList<Guid> NodeIds { get; }

        /// <summary>
        /// Gets the collection to take apart before the next look, or null.
        /// </summary>
        public string? CollectionSha256 { get; }

        /// <summary>
        /// Gets the answer whether one machine may take the new job before the others.
        /// </summary>
        public bool HasHeadStart { get; }
    }
}
