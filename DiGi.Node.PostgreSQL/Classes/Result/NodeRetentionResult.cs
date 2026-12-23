namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What one pass of the retention clean-up deleted.
    /// </summary>
    public class NodeRetentionResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRetentionResult"/> class.
        /// </summary>
        /// <param name="jobCount">The finished jobs outside workflows deleted, with their logs and claim history.</param>
        /// <param name="noticeCount">The jobs whose creators were told that they will be deleted.</param>
        /// <param name="eventCount">The events deleted.</param>
        /// <param name="nodeCount">The revoked machines deleted.</param>
        /// <param name="accessCount">The ended grants and invitations deleted.</param>
        /// <param name="packageCount">The withdrawn scripts of users deleted.</param>
        /// <param name="sessionCount">The expired sessions deleted.</param>
        /// <param name="pairingCount">The finished pairings deleted.</param>
        /// <param name="alarmCount">The operator alarms deleted.</param>
        /// <param name="workflowCount">The finished workflows deleted, with their jobs.</param>
        public NodeRetentionResult(
            int jobCount,
            int noticeCount,
            int eventCount,
            int nodeCount,
            int accessCount,
            int packageCount,
            int sessionCount,
            int pairingCount,
            int alarmCount,
            int workflowCount)
        {
            JobCount = jobCount;
            NoticeCount = noticeCount;
            EventCount = eventCount;
            NodeCount = nodeCount;
            AccessCount = accessCount;
            PackageCount = packageCount;
            SessionCount = sessionCount;
            PairingCount = pairingCount;
            AlarmCount = alarmCount;
            WorkflowCount = workflowCount;
        }

        /// <summary>
        /// Gets the ended grants and invitations deleted.
        /// </summary>
        public int AccessCount { get; }

        /// <summary>
        /// Gets the operator alarms deleted.
        /// </summary>
        public int AlarmCount { get; }

        /// <summary>
        /// Gets the events deleted.
        /// </summary>
        public int EventCount { get; }

        /// <summary>
        /// Gets the finished jobs outside workflows deleted, with their logs and claim history.
        /// </summary>
        public int JobCount { get; }

        /// <summary>
        /// Gets the revoked machines deleted.
        /// </summary>
        public int NodeCount { get; }

        /// <summary>
        /// Gets the jobs whose creators were told that they will be deleted.
        /// </summary>
        public int NoticeCount { get; }

        /// <summary>
        /// Gets the withdrawn scripts of users deleted.
        /// </summary>
        public int PackageCount { get; }

        /// <summary>
        /// Gets the finished pairings deleted.
        /// </summary>
        public int PairingCount { get; }

        /// <summary>
        /// Gets the expired sessions deleted.
        /// </summary>
        public int SessionCount { get; }

        /// <summary>
        /// Gets the finished workflows deleted, with their jobs.
        /// </summary>
        public int WorkflowCount { get; }
    }
}
