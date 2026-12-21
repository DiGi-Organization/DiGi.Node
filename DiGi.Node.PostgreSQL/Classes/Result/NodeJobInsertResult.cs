using DiGi.Node.PostgreSQL.Enums;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to a request to create a job.
    /// </summary>
    public class NodeJobInsertResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobInsertResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the request.</param>
        /// <param name="jobId">The job that was added or found, or null when there is none.</param>
        public NodeJobInsertResult(NodeInsertOutcome outcome, Guid? jobId)
        {
            Outcome = outcome;
            JobId = jobId;
        }

        /// <summary>
        /// Gets what became of the request.
        /// </summary>
        public NodeInsertOutcome Outcome { get; }

        /// <summary>
        /// Gets the job that was added or found, or null when there is none.
        /// </summary>
        public Guid? JobId { get; }
    }
}
