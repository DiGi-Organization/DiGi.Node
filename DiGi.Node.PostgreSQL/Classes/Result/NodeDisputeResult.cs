using DiGi.Node.PostgreSQL.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What marking a machine as disputed did.
    /// </summary>
    public class NodeDisputeResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDisputeResult"/> class.
        /// </summary>
        /// <param name="nodeTransitionOutcome">Done when the mark was set now, Repeated when the machine was marked already and only the evidence grew.</param>
        /// <param name="isOperatorOnly">True when only the operator can clear the mark.</param>
        /// <param name="machineName">The name of the machine, or null.</param>
        public NodeDisputeResult(NodeTransitionOutcome nodeTransitionOutcome, bool isOperatorOnly = false, string? machineName = null)
        {
            Outcome = nodeTransitionOutcome;
            IsOperatorOnly = isOperatorOnly;
            MachineName = machineName;
        }

        /// <summary>
        /// Gets a value indicating whether only the operator can clear the mark, because the machine had too many of them lately.
        /// </summary>
        public bool IsOperatorOnly { get; }

        /// <summary>
        /// Gets the name of the machine, or null.
        /// </summary>
        public string? MachineName { get; }

        /// <summary>
        /// Gets the outcome: Done when the mark was set now, Repeated when the machine was marked already, NotFound when there is no such machine.
        /// </summary>
        public NodeTransitionOutcome Outcome { get; }
    }
}
