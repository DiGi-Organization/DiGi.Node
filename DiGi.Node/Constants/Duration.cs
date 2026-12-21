using System;

namespace DiGi.Node.Constants
{
    /// <summary>
    /// The periods of a job that are fixed by the design. A period that can be changed is a setting, not listed here.
    /// </summary>
    public static class Duration
    {
        /// <summary>
        /// The time a claim stays valid without a progress message.
        /// </summary>
        public static readonly TimeSpan Lease = TimeSpan.FromSeconds(120);

        /// <summary>
        /// The time after a start of the server during which no lease and no interrupted job is ended, so an outage of the server ends nobody's job.
        /// </summary>
        public static readonly TimeSpan StartGrace = TimeSpan.FromSeconds(180);

        /// <summary>
        /// The time for which a machine does not claim a job it handed back.
        /// </summary>
        public static readonly TimeSpan HandBackHold = TimeSpan.FromSeconds(900);

        /// <summary>
        /// The time for which only the best-ranked free machine may claim a job that any machine may run.
        /// </summary>
        public static readonly TimeSpan HeadStart = TimeSpan.FromSeconds(3);

        /// <summary>
        /// The time after its end during which the result of an expired job is still accepted.
        /// </summary>
        public static readonly TimeSpan LateResult = TimeSpan.FromDays(7);

        /// <summary>
        /// The time for which the data of an account that no longer exists is kept before it is deleted.
        /// </summary>
        public static readonly TimeSpan OrphanGrace = TimeSpan.FromDays(7);

        /// <summary>
        /// The age a machine and a grant on it must have before the machine claims a job that does not name it.
        /// </summary>
        public static readonly TimeSpan AnyMachineAge = TimeSpan.FromHours(24);

        /// <summary>
        /// The time from a change that shortens a retention period to its start, in which it can be taken back.
        /// </summary>
        public static readonly TimeSpan RetentionDelay = TimeSpan.FromDays(7);
    }
}
