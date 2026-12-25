namespace DiGi.Node.Constants
{
    /// <summary>
    /// The keys of the operator alarms (17 §3.6, D92). An alarm with a key is open until it is over, and the key names what it is about, never the data of a user.
    /// </summary>
    public static class AlarmKey
    {
        /// <summary>
        /// The pairing budget of all addresses together is used up. Severity Security.
        /// </summary>
        public const string PairingBudget = "pairing.budget";

        /// <summary>
        /// A <c>minimumVersion</c> above the newest published release was ignored. Severity Warning.
        /// </summary>
        public const string MinimumVersionIgnored = "version.minimumIgnored";

        /// <summary>
        /// The timer of the sweeps and timely events has not finished a run for too long.
        /// </summary>
        public const string SweepStalled = "sweep.stalled";

        /// <summary>
        /// A machine got its third dispute within 30 days, so only the operator can clear the mark. The id of the machine follows. Severity Decision.
        /// </summary>
        public const string MachineDisputed = "machine.disputed";

        /// <summary>
        /// The same server step failed three times in a row. The name of the step follows. Severity Warning.
        /// </summary>
        public const string ServerStepFailed = "serverStep.failed";
    }
}
