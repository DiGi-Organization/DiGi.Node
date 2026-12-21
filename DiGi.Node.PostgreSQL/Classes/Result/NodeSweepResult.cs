namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What one pass of the sweep changed.
    /// </summary>
    public class NodeSweepResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSweepResult"/> class.
        /// </summary>
        /// <param name="leaseCount">The jobs whose lease ran out.</param>
        /// <param name="windowCount">The interrupted jobs returned to the queue or expired after their window.</param>
        /// <param name="approvalCount">The requests nobody answered in time.</param>
        /// <param name="unrunnableCount">The waiting jobs whose package or machine is gone.</param>
        /// <param name="waitingCount">The jobs that waited too long for a machine.</param>
        /// <param name="hasMore">True when a batch was full, so another pass may find more.</param>
        public NodeSweepResult(int leaseCount, int windowCount, int approvalCount, int unrunnableCount, int waitingCount, bool hasMore)
        {
            LeaseCount = leaseCount;
            WindowCount = windowCount;
            ApprovalCount = approvalCount;
            UnrunnableCount = unrunnableCount;
            WaitingCount = waitingCount;
            HasMore = hasMore;
        }

        /// <summary>
        /// Gets the requests nobody answered in time.
        /// </summary>
        public int ApprovalCount { get; }

        /// <summary>
        /// Gets the answer whether a batch was full, so another pass may find more.
        /// </summary>
        public bool HasMore { get; }

        /// <summary>
        /// Gets the jobs whose lease ran out.
        /// </summary>
        public int LeaseCount { get; }

        /// <summary>
        /// Gets the waiting jobs whose package or machine is gone.
        /// </summary>
        public int UnrunnableCount { get; }

        /// <summary>
        /// Gets the jobs that waited too long for a machine.
        /// </summary>
        public int WaitingCount { get; }

        /// <summary>
        /// Gets the interrupted jobs returned to the queue or expired after their window.
        /// </summary>
        public int WindowCount { get; }
    }
}
