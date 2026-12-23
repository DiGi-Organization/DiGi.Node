using DiGi.Node.PostgreSQL.Enums;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What became of the start of a workflow.
    /// </summary>
    public class NodeWorkflowInsertResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowInsertResult"/> class.
        /// </summary>
        /// <param name="outcome">What happened.</param>
        /// <param name="workflowId">The id of the workflow, the first one for a repeated request, or null.</param>
        public NodeWorkflowInsertResult(NodeInsertOutcome outcome, Guid? workflowId = null)
        {
            Outcome = outcome;
            WorkflowId = workflowId;
        }

        /// <summary>
        /// Gets what happened.
        /// </summary>
        public NodeInsertOutcome Outcome { get; }

        /// <summary>
        /// Gets the id of the workflow, the first one for a repeated request, or null.
        /// </summary>
        public Guid? WorkflowId { get; }
    }
}
