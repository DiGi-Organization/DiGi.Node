namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What became of the approval of a pairing.
    /// </summary>
    public enum NodeApproveOutcome
    {
        /// <summary>
        /// No outcome.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// The request or the pairing row is not usable.
        /// </summary>
        Invalid = 1,

        /// <summary>
        /// There is no such pairing to approve, or the machine to replace is not one of the caller's.
        /// </summary>
        NotFound = 2,

        /// <summary>
        /// The database does not answer or is not configured.
        /// </summary>
        Unavailable = 3,

        /// <summary>
        /// The account is at its machine limit and replaces nothing.
        /// </summary>
        LimitReached = 4,

        /// <summary>
        /// The public key is already registered to a machine.
        /// </summary>
        KeyTaken = 5,

        /// <summary>
        /// The pairing was approved and the machine exists.
        /// </summary>
        Approved = 6,
    }
}
