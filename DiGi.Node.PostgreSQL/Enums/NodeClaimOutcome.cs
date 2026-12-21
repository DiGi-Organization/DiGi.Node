namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What became of a claim of a job by a machine.
    /// </summary>
    public enum NodeClaimOutcome
    {
        /// <summary>
        /// Nothing was tried: there is no connection or the request is not complete.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// A job was given to the machine.
        /// </summary>
        Claimed = 1,

        /// <summary>
        /// No job waits that this machine may run now.
        /// </summary>
        NoJob = 2,

        /// <summary>
        /// The operator has stopped the service.
        /// </summary>
        ServiceStopped = 3,

        /// <summary>
        /// The machine is unknown or revoked.
        /// </summary>
        NodeNotFound = 4,

        /// <summary>
        /// The machine has no owner whose account still exists.
        /// </summary>
        OwnerDeleted = 5,

        /// <summary>
        /// The machine has not passed its sandbox check, has too old a Windows, or has not reported its specification, budget or runtime.
        /// </summary>
        NotReady = 6,

        /// <summary>
        /// The accounts or the stop could not be read; try again later.
        /// </summary>
        Unavailable = 7,
    }
}
