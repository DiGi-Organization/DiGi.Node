using DiGi.Node.PostgreSQL.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to a claim of a job by a machine.
    /// </summary>
    public class NodeClaimResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeClaimResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the claim.</param>
        /// <param name="nodeJob">The job given to the machine, or null.</param>
        public NodeClaimResult(NodeClaimOutcome outcome, DiGi.Node.Classes.NodeJob? nodeJob = null)
        {
            Outcome = outcome;
            NodeJob = nodeJob;
        }

        /// <summary>
        /// Gets what became of the claim.
        /// </summary>
        public NodeClaimOutcome Outcome { get; }

        /// <summary>
        /// Gets the job given to the machine, with its claim id, or null.
        /// </summary>
        public DiGi.Node.Classes.NodeJob? NodeJob { get; }
    }
}
