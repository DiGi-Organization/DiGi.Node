using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to a change of the state of a job.
    /// </summary>
    public class NodeTransitionResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTransitionResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the change.</param>
        /// <param name="nodeJob">The job after the change, or null.</param>
        /// <param name="cancel">True when the machine must stop the worker of this claim.</param>
        /// <param name="nodeJobReason">Why the machine must stop it.</param>
        public NodeTransitionResult(NodeTransitionOutcome outcome, DiGi.Node.Classes.NodeJob? nodeJob = null, bool cancel = false, NodeJobReason nodeJobReason = NodeJobReason.Undefined)
        {
            Outcome = outcome;
            NodeJob = nodeJob;
            Cancel = cancel;
            NodeJobReason = nodeJobReason;
        }

        /// <summary>
        /// Gets what became of the change.
        /// </summary>
        public NodeTransitionOutcome Outcome { get; }

        /// <summary>
        /// Gets the job after the change, or null.
        /// </summary>
        public DiGi.Node.Classes.NodeJob? NodeJob { get; }

        /// <summary>
        /// Gets the answer whether the machine must stop the worker of this claim.
        /// </summary>
        public bool Cancel { get; }

        /// <summary>
        /// Gets why the machine must stop the worker.
        /// </summary>
        public NodeJobReason NodeJobReason { get; }
    }
}
