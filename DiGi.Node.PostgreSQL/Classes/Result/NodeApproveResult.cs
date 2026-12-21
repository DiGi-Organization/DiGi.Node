using DiGi.Node.PostgreSQL.Enums;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to the approval of a pairing.
    /// </summary>
    public class NodeApproveResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeApproveResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the approval.</param>
        /// <param name="nodeId">The machine of the pairing, or null when there is none.</param>
        public NodeApproveResult(NodeApproveOutcome outcome, Guid? nodeId = null)
        {
            Outcome = outcome;
            NodeId = nodeId;
        }

        /// <summary>
        /// Gets what became of the approval.
        /// </summary>
        public NodeApproveOutcome Outcome { get; }

        /// <summary>
        /// Gets the machine of the pairing, or null when there is none.
        /// </summary>
        public Guid? NodeId { get; }
    }
}
