namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What became of a step of an upload of an artifact.
    /// </summary>
    public enum NodeArtifactOutcome
    {
        /// <summary>
        /// Nothing was tried: there is no connection.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// It was done, or had been done before.
        /// </summary>
        Done = 1,

        /// <summary>
        /// The upload does not exist for this account or this claim.
        /// </summary>
        NotFound = 2,

        /// <summary>
        /// The upload is committed already and takes no more parts.
        /// </summary>
        Conflict = 3,

        /// <summary>
        /// The parts together are larger than an artifact may be.
        /// </summary>
        TooLarge = 4,

        /// <summary>
        /// The account has too many unfinished uploads, or they are too large together.
        /// </summary>
        LimitReached = 5,

        /// <summary>
        /// The upload does not fit into the stored files the account may have.
        /// </summary>
        QuotaExceeded = 6,

        /// <summary>
        /// The outputs of the job are larger than its package says.
        /// </summary>
        OutputLimitExceeded = 7,
    }
}
