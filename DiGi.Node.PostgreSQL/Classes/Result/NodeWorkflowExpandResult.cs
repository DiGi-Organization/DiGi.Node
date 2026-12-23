using DiGi.Node.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What became of the expansion of one step.
    /// </summary>
    public class NodeWorkflowExpandResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowExpandResult"/> class.
        /// </summary>
        /// <param name="nodeJobReason">Why the workflow must fail, or Undefined.</param>
        /// <param name="jobCount">The number of jobs that now wait for a machine.</param>
        /// <param name="collectionSha256">The collection to take apart first, or null. Nothing was stored then.</param>
        /// <param name="hasHeadStart">True when one machine may take the new job before the others.</param>
        /// <param name="refusedJobCount">The number of jobs the step would have made when that was too many, or null.</param>
        public NodeWorkflowExpandResult(NodeJobReason nodeJobReason, int jobCount = 0, string? collectionSha256 = null, bool hasHeadStart = false, long? refusedJobCount = null)
        {
            Reason = nodeJobReason;
            JobCount = jobCount;
            CollectionSha256 = collectionSha256;
            HasHeadStart = hasHeadStart;
            RefusedJobCount = refusedJobCount;
        }

        /// <summary>
        /// Gets why the workflow must fail, or Undefined.
        /// </summary>
        public NodeJobReason Reason { get; }

        /// <summary>
        /// Gets the number of jobs that now wait for a machine.
        /// </summary>
        public int JobCount { get; }

        /// <summary>
        /// Gets the collection to take apart first, or null. Nothing was stored then.
        /// </summary>
        public string? CollectionSha256 { get; }

        /// <summary>
        /// Gets the answer whether one machine may take the new job before the others.
        /// </summary>
        public bool HasHeadStart { get; }

        /// <summary>
        /// Gets the number of jobs the step would have made when that was too many, or null.
        /// </summary>
        public long? RefusedJobCount { get; }
    }
}
