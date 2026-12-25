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

        /// <summary>
        /// The time a pairing code stays valid.
        /// </summary>
        public static readonly TimeSpan PairingCode = TimeSpan.FromMinutes(10);

        /// <summary>
        /// The shortest time between two polls of the pairing token.
        /// </summary>
        public static readonly TimeSpan PairingPoll = TimeSpan.FromSeconds(5);

        /// <summary>
        /// The time after the first answer of the pairing token during which a repeat answers the same.
        /// </summary>
        public static readonly TimeSpan PairingRepeat = TimeSpan.FromMinutes(2);

        /// <summary>
        /// The time a session challenge stays valid.
        /// </summary>
        public static readonly TimeSpan SessionChallenge = TimeSpan.FromSeconds(60);

        /// <summary>
        /// The time an account is locked out of pairing approvals after too many failures (04 §8).
        /// </summary>
        public static readonly TimeSpan PairingApprovalLockout = TimeSpan.FromHours(1);

        /// <summary>
        /// The window of <see cref="Limit.SessionSignatureFailuresBeforeEvent"/> failed session signatures of one machine.
        /// </summary>
        public static readonly TimeSpan SessionFailureWindow = TimeSpan.FromHours(1);

        /// <summary>
        /// The time a session token of a machine stays valid.
        /// </summary>
        public static readonly TimeSpan Session = TimeSpan.FromMinutes(15);

        /// <summary>
        /// The time a job token or a delivery token stays valid.
        /// </summary>
        public static readonly TimeSpan JobToken = TimeSpan.FromMinutes(15);

        /// <summary>
        /// The age of a key from which a session opens only the rotation routes.
        /// </summary>
        public static readonly TimeSpan KeyRotation = TimeSpan.FromDays(30);

        /// <summary>
        /// The time a new key waits for its confirmation before it is dropped.
        /// </summary>
        public static readonly TimeSpan PendingKey = TimeSpan.FromDays(7);

        /// <summary>
        /// The time after which an unused key is revoked.
        /// </summary>
        public static readonly TimeSpan UnusedKey = TimeSpan.FromDays(90);

        /// <summary>
        /// The shortest time between two progress messages of a job.
        /// </summary>
        public static readonly TimeSpan Progress = TimeSpan.FromSeconds(2);

        /// <summary>
        /// The shortest time between two accepted checkpoints of a job.
        /// </summary>
        public static readonly TimeSpan Checkpoint = TimeSpan.FromSeconds(30);

        /// <summary>
        /// How long the server keeps the settings for everybody in memory before it reads them again (24 §6).
        /// </summary>
        public static readonly TimeSpan SettingRenewal = TimeSpan.FromSeconds(60);

        /// <summary>
        /// How far back the operator's list of alarms reaches for the alarms that are over (17 §3.6); an alarm that is still open is always listed.
        /// </summary>
        public static readonly TimeSpan AlarmHistory = TimeSpan.FromDays(90);

        /// <summary>
        /// The pause between two passes of the timer of the sweeps and timely events (17 §7.2, D26).
        /// </summary>
        public static readonly TimeSpan SweepInterval = TimeSpan.FromSeconds(60);

        /// <summary>
        /// How long no job of a workflow can run or start before its owner is told that it is stuck (17 §3.5).
        /// </summary>
        public static readonly TimeSpan WorkflowStuck = TimeSpan.FromMinutes(10);

        /// <summary>
        /// The time without a finished pass after which the operator is told that the timer stands (17 §3.6).
        /// </summary>
        public static readonly TimeSpan SweepStall = TimeSpan.FromMinutes(15);

        /// <summary>
        /// How long an unfinished upload of an artifact is kept after its last part (18 §4.2).
        /// </summary>
        public static readonly TimeSpan ArtifactUpload = TimeSpan.FromHours(24);

        /// <summary>
        /// The longest time the check of one upload of a user may take (<c>server.upload</c>, 18 §7).
        /// </summary>
        public static readonly TimeSpan ServerUpload = TimeSpan.FromMinutes(10);

        /// <summary>
        /// The longest time the comparison of one county part for the overview may take (<c>server.results.overview</c>, 25 §4.3).
        /// </summary>
        public static readonly TimeSpan ResultOverview = TimeSpan.FromMinutes(60);

        /// <summary>
        /// How long the comparison of one county part is answered from memory (25 §4.3).
        /// </summary>
        public static readonly TimeSpan ResultOverviewKept = TimeSpan.FromHours(1);

        /// <summary>
        /// How long the answer about an upload is kept for a request that asks again (18 §7).
        /// </summary>
        public static readonly TimeSpan ServerStepAnswer = TimeSpan.FromMinutes(10);

        /// <summary>
        /// The pause between two passes of the daily work: account reconciliation, unused machines and retention.
        /// </summary>
        public static readonly TimeSpan DailySweep = TimeSpan.FromDays(1);

        /// <summary>
        /// The time within which the dispute marks of a machine are counted against <see cref="Limit.OwnerClearableDisputes"/> (07 §6).
        /// </summary>
        public static readonly TimeSpan DisputeWindow = TimeSpan.FromDays(30);
    }
}
