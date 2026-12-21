namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What one reconciliation of the accounts changed.
    /// </summary>
    public class NodeReconcileResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReconcileResult"/> class.
        /// </summary>
        /// <param name="missingCount">The accounts newly found missing.</param>
        /// <param name="restoredCount">The missing accounts that are back.</param>
        /// <param name="releasedCount">The accounts whose machines, grants and unfinished jobs were ended after the grace.</param>
        /// <param name="deletedCount">The accounts whose remaining data was deleted.</param>
        public NodeReconcileResult(int missingCount, int restoredCount, int releasedCount, int deletedCount)
        {
            MissingCount = missingCount;
            RestoredCount = restoredCount;
            ReleasedCount = releasedCount;
            DeletedCount = deletedCount;
        }

        /// <summary>
        /// Gets the accounts whose remaining data was deleted.
        /// </summary>
        public int DeletedCount { get; }

        /// <summary>
        /// Gets the accounts newly found missing.
        /// </summary>
        public int MissingCount { get; }

        /// <summary>
        /// Gets the accounts whose machines, grants and unfinished jobs were ended after the grace.
        /// </summary>
        public int ReleasedCount { get; }

        /// <summary>
        /// Gets the missing accounts that are back.
        /// </summary>
        public int RestoredCount { get; }
    }
}
