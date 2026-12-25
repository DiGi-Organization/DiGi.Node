namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What a change of the AI permissions, or an answer to a waiting request, did.
    /// </summary>
    public enum NodeAiOutcome
    {
        /// <summary>
        /// The database could not be asked.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// It was done.
        /// </summary>
        Done = 1,

        /// <summary>
        /// It was already so.
        /// </summary>
        Repeated = 2,

        /// <summary>
        /// The request is not in a state that allows it.
        /// </summary>
        Conflict = 3,

        /// <summary>
        /// There is no such job, workflow, machine or token.
        /// </summary>
        NotFound = 4,

        /// <summary>
        /// What was asked cannot be saved or done.
        /// </summary>
        Invalid = 5,

        /// <summary>
        /// The service is stopped.
        /// </summary>
        Unavailable = 6,

        /// <summary>
        /// All AI models of the account are paused.
        /// </summary>
        AiPaused = 7,

        /// <summary>
        /// The permissions deny it.
        /// </summary>
        AiDenied = 8,

        /// <summary>
        /// A limit is reached.
        /// </summary>
        LimitReached = 9,

        /// <summary>
        /// It loosens the permissions, which needs a sign-in within the last hour.
        /// </summary>
        SessionNotFresh = 10,
    }
}
