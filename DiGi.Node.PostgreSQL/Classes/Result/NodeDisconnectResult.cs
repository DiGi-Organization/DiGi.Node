using DiGi.Node.PostgreSQL.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to the disconnection of all machines of one account (04 §5.2, D104).
    /// </summary>
    public class NodeDisconnectResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDisconnectResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the request.</param>
        /// <param name="nodeCount">The number of machines the account owned and lost.</param>
        /// <param name="jobCount">The number of jobs it ended.</param>
        /// <param name="nodeIds">The machines whose held heartbeat has to be answered at once.</param>
        public NodeDisconnectResult(NodeTransitionOutcome outcome, int nodeCount = 0, int jobCount = 0, IEnumerable<Guid>? nodeIds = null)
        {
            Outcome = outcome;
            NodeCount = nodeCount;
            JobCount = jobCount;
            NodeIds = nodeIds is null ? [] : [.. nodeIds];
        }

        /// <summary>
        /// Gets the number of jobs the disconnection ended.
        /// </summary>
        public int JobCount { get; }

        /// <summary>
        /// Gets the number of machines the account owned and lost: removed with their sessions, or, when another account owns them as well, only left by this account.
        /// </summary>
        public int NodeCount { get; }

        /// <summary>
        /// Gets the machines that held a job of the account or were removed, so a caller can answer their held heartbeats at once.
        /// </summary>
        public List<Guid> NodeIds { get; }

        /// <summary>
        /// Gets what became of the request.
        /// </summary>
        public NodeTransitionOutcome Outcome { get; }
    }
}
