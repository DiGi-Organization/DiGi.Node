namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What became of a change of the state of a job.
    /// </summary>
    public enum NodeTransitionOutcome
    {
        /// <summary>
        /// Nothing was tried: there is no connection.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// The change was made.
        /// </summary>
        Done = 1,

        /// <summary>
        /// The change was made before; nothing was changed now.
        /// </summary>
        Repeated = 2,

        /// <summary>
        /// The job is in another state or held by another claim, or the change is not allowed.
        /// </summary>
        Conflict = 3,

        /// <summary>
        /// The job or the machine does not exist.
        /// </summary>
        NotFound = 4,

        /// <summary>
        /// The request is not complete or a value is not allowed.
        /// </summary>
        Invalid = 5,

        /// <summary>
        /// The service is stopped or its settings could not be read; try again later.
        /// </summary>
        Unavailable = 6,

        /// <summary>
        /// The report came sooner than the shortest time between two; nothing was changed, and it may be sent again.
        /// </summary>
        TooEarly = 7,
    }
}
