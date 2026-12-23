using DiGi.Node.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A running workflow that has jobs left and none on a machine, to be checked for a machine that can start one.
    /// </summary>
    public class NodeWaitingWorkflowResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWaitingWorkflowResult"/> class.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account that owns it.</param>
        /// <param name="packageIds">The scripts of its queued jobs, each once; empty when every job left waits for its own machine to come back.</param>
        /// <param name="target">The choice of machine.</param>
        /// <param name="nodeId">The named machine, or null.</param>
        /// <param name="allowedNodeIds">The machines it may run on, or null for any.</param>
        public NodeWaitingWorkflowResult(Guid workflowId, int userId, List<Guid> packageIds, NodeJobTarget target, Guid? nodeId, List<Guid>? allowedNodeIds)
        {
            WorkflowId = workflowId;
            UserId = userId;
            PackageIds = packageIds;
            Target = target;
            NodeId = nodeId;
            AllowedNodeIds = allowedNodeIds;
        }

        /// <summary>
        /// Gets the workflow.
        /// </summary>
        public Guid WorkflowId { get; }

        /// <summary>
        /// Gets the account that owns the workflow.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets the scripts of the queued jobs, each once. It is empty when every job left waits for its own machine to come back.
        /// </summary>
        public List<Guid> PackageIds { get; }

        /// <summary>
        /// Gets the choice of machine.
        /// </summary>
        public NodeJobTarget Target { get; }

        /// <summary>
        /// Gets the named machine, or null.
        /// </summary>
        public Guid? NodeId { get; }

        /// <summary>
        /// Gets the machines the workflow may run on, or null for any.
        /// </summary>
        public List<Guid>? AllowedNodeIds { get; }
    }
}
