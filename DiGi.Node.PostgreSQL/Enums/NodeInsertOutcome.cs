namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What became of a request to add something.
    /// </summary>
    public enum NodeInsertOutcome
    {
        /// <summary>
        /// Nothing was tried: there is no connection.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// It was added.
        /// </summary>
        Inserted = 1,

        /// <summary>
        /// The same request was answered before; nothing was added.
        /// </summary>
        Repeated = 2,

        /// <summary>
        /// Something else already holds the key, the name or the request id.
        /// </summary>
        Conflict = 3,

        /// <summary>
        /// A limit of the account is reached.
        /// </summary>
        LimitReached = 4,

        /// <summary>
        /// The service is stopped or its settings could not be read; try again later.
        /// </summary>
        Unavailable = 5,

        /// <summary>
        /// The machine or the package does not exist for this account.
        /// </summary>
        NotFound = 6,

        /// <summary>
        /// The request is not complete or not allowed.
        /// </summary>
        Invalid = 7,

        /// <summary>
        /// The stored files of the account would exceed their limit.
        /// </summary>
        QuotaExceeded = 8,

        /// <summary>
        /// All AI models of the account are paused.
        /// </summary>
        AiPaused = 9,

        /// <summary>
        /// The AI permissions deny the run.
        /// </summary>
        AiDenied = 10,
    }
}
