namespace DiGi.Node.PostgreSQL.Enums
{
    /// <summary>
    /// What became of a change of a setting.
    /// </summary>
    public enum NodeSettingChangeOutcome
    {
        /// <summary>
        /// Nothing was tried: there is no connection.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// The value counts now.
        /// </summary>
        Stored = 1,

        /// <summary>
        /// The value shortens a retention period and counts after the delay.
        /// </summary>
        Delayed = 2,

        /// <summary>
        /// The setting or the level does not exist, or a user asked for a looser limit.
        /// </summary>
        NotAllowed = 3,

        /// <summary>
        /// An account or a reason is missing.
        /// </summary>
        Invalid = 4,

        /// <summary>
        /// The value is outside the range of the setting.
        /// </summary>
        OutOfRange = 5,

        /// <summary>
        /// The value would break a pair of settings that depend on each other.
        /// </summary>
        Conflict = 6,

        /// <summary>
        /// The stored values could not be read.
        /// </summary>
        Unavailable = 7,
    }
}
