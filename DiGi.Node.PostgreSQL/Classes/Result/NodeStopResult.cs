using DiGi.Node.PostgreSQL.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to a stop of the service or of one package, or to the end of a stop.
    /// </summary>
    public class NodeStopResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStopResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the request.</param>
        /// <param name="jobCount">The number of jobs it ended.</param>
        public NodeStopResult(NodeTransitionOutcome outcome, int jobCount = 0)
        {
            Outcome = outcome;
            JobCount = jobCount;
        }

        /// <summary>
        /// Gets the number of jobs the stop ended.
        /// </summary>
        public int JobCount { get; }

        /// <summary>
        /// Gets what became of the request.
        /// </summary>
        public NodeTransitionOutcome Outcome { get; }
    }
}
