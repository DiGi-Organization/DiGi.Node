namespace DiGi.Node.Constants
{
    /// <summary>
    /// The fixed limits of the node protocol, shared by the server and the tray. A limit that can be changed is a setting, not listed here.
    /// </summary>
    public static class Limit
    {
        /// <summary>
        /// The largest number of log lines in one progress message.
        /// </summary>
        public const int ProgressLogLines = 20;

        /// <summary>
        /// The largest number of characters of one log line.
        /// </summary>
        public const int LogLineLength = 500;

        /// <summary>
        /// The largest number of log lines kept for a job; the oldest are dropped.
        /// </summary>
        public const int JobLogLines = 2000;

        /// <summary>
        /// The largest size of the input JSON of a job in bytes.
        /// </summary>
        public const int InputJsonBytes = 256 * 1024;

        /// <summary>
        /// The longest name of a saved setup, in characters.
        /// </summary>
        public const int SetupNameLength = 60;

        /// <summary>
        /// The largest size of the result JSON of a job in bytes.
        /// </summary>
        public const int ResultJsonBytes = 1024 * 1024;

        /// <summary>
        /// The largest size of a checkpoint JSON in bytes.
        /// </summary>
        public const int CheckpointJsonBytes = 256 * 1024;

        /// <summary>
        /// The largest size of the message of a failed job in bytes.
        /// </summary>
        public const int ErrorMessageBytes = 4 * 1024;

        /// <summary>
        /// The longest wall-clock limit a system package may declare, in minutes: 12 hours (04 §8).
        /// </summary>
        public const int SystemWallClockMinutes = 12 * 60;

        /// <summary>
        /// The longest wall-clock limit a user package may declare, in minutes: 1 hour (04 §8).
        /// </summary>
        public const int UserWallClockMinutes = 60;

        /// <summary>
        /// The largest size of a system package in bytes.
        /// </summary>
        public const int SystemPackageBytes = 50 * 1024 * 1024;

        /// <summary>
        /// The number of items a list answers when the caller does not say.
        /// </summary>
        public const int DefaultTake = 50;

        /// <summary>
        /// The largest number of items a list answers.
        /// </summary>
        public const int MaxTake = 200;

        /// <summary>
        /// The number of pairings one address may start in an hour, counted on <c>Query.ClientAddress</c> (04 §8, D133).
        /// </summary>
        public const int PairingStartsPerAddressPerHour = 10;

        /// <summary>
        /// The number of pairings all addresses together may start in an hour. Beyond it the answer is 429 and an operator alarm is raised (04 §8); set in DiGi-Organization/DiGi.Node#6.
        /// </summary>
        public const int PairingStartsAllAddressesPerHour = 100;

        /// <summary>
        /// The number of failed pairing approvals of one account in an hour, after which the account is locked out of approvals for an hour with a Security event (04 §8).
        /// </summary>
        public const int PairingApprovalsPerAccountPerHour = 10;

        /// <summary>
        /// The number of failed lookups or approvals of one pairing code, after which the code is invalid (04 §8).
        /// </summary>
        public const int PairingCodeFailures = 5;

        /// <summary>
        /// The number of session challenges one address may ask for in a minute, counted on <c>Query.ClientAddress</c> (04 §8, D133).
        /// </summary>
        public const int SessionChallengesPerAddressPerMinute = 30;

        /// <summary>
        /// The number of sessions one machine may open in a minute (04 §8).
        /// </summary>
        public const int SessionTokensPerNodePerMinute = 10;

        /// <summary>
        /// The number of sessions one machine may open in an hour (04 §8).
        /// </summary>
        public const int SessionTokensPerNodePerHour = 60;

        /// <summary>
        /// The number of failed session signatures of one machine within <see cref="Duration.SessionFailureWindow"/>, after which an event is raised for its owners (04 §2.5). The machine itself is never locked out.
        /// </summary>
        public const int SessionSignatureFailuresBeforeEvent = 10;

        /// <summary>
        /// The largest size of the uncompressed content of an artifact in bytes: 1 GiB (18 §4.1).
        /// </summary>
        public const long ArtifactContentBytes = 1024L * 1024L * 1024L;

        /// <summary>
        /// The largest number of elements of an artifact of objects (18 §4.1).
        /// </summary>
        public const int ArtifactElements = 1000000;

        /// <summary>
        /// The largest number of characters of the file name of an artifact (18 §4.1).
        /// </summary>
        public const int ArtifactFileNameLength = 255;

        /// <summary>
        /// The largest size of a single text or number inside an artifact of objects in bytes: 64 MiB. It bounds the memory the check of an upload takes.
        /// </summary>
        public const int ArtifactTokenBytes = 64 * 1024 * 1024;

        /// <summary>
        /// The largest size of an artifact as it is stored, compressed: 256 MiB (18 §4.1).
        /// </summary>
        public const long ArtifactStoredBytes = 256L * 1024L * 1024L;

        /// <summary>
        /// The largest size of one part of an upload, compressed: 64 MiB, below what the proxy lets through (18 §4.2).
        /// </summary>
        public const int ArtifactPartBytes = 64 * 1024 * 1024;

        /// <summary>
        /// The largest number of parts of one upload. The parts of a slow link are small, but each costs a file.
        /// </summary>
        public const int ArtifactParts = 1000;

        /// <summary>
        /// The number of unfinished uploads an account may have (18 §4.2).
        /// </summary>
        public const int ArtifactUploads = 20;

        /// <summary>
        /// What the unfinished uploads of an account may take together, compressed: 2 GiB (18 §4.2).
        /// </summary>
        public const long ArtifactUploadBytes = 2L * 1024L * 1024L * 1024L;

        /// <summary>
        /// The largest number of values a map declares (25 §5.2).
        /// </summary>
        public const int MapValues = 10;

        /// <summary>
        /// The largest number of rows the map files of one workflow have together (25 §5.2).
        /// </summary>
        public const int MapRows = 1000000;

        /// <summary>
        /// The longest line of a map file, in characters.
        /// </summary>
        public const int MapLineCharacters = 1024;

        /// <summary>
        /// The largest number of finished tiles one answer of the map route holds.
        /// </summary>
        public const int MapTiles = 200;

        /// <summary>
        /// The most jobs and workflows of one AI subject queued or running, unless the user changed it (19 §4).
        /// </summary>
        public const int AiActiveJobs = 5;

        /// <summary>
        /// The most jobs and workflows one AI subject creates in an hour, unless the user changed it (19 §4).
        /// </summary>
        public const int AiJobsPerHour = 20;

        /// <summary>
        /// The most workflows of one AI subject running, unless the user changed it (19 §4, D115).
        /// </summary>
        public const int AiRunningWorkflows = 2;

        /// <summary>
        /// The most requests of AI models of one account that wait for an answer (19 §4).
        /// </summary>
        public const int AiWaitingRequests = 20;

        /// <summary>
        /// The most rules of one AI subject (19 §4).
        /// </summary>
        public const int AiRules = 50;

        /// <summary>
        /// The most characters of a model's reason that are kept (19 §5).
        /// </summary>
        public const int AiReasonLength = 300;

        /// <summary>
        /// The largest stored permissions of one AI subject, in bytes (19 §7).
        /// </summary>
        public const int AiSettingsBytes = 32 * 1024;

        /// <summary>
        /// The number of bytes the settings in GB count as one.
        /// </summary>
        public const long GigabyteBytes = 1024L * 1024L * 1024L;

        /// <summary>
        /// The number of dispute marks within <see cref="Duration.DisputeWindow"/> that an owner of a machine may clear; a later mark only the operator can clear (07 §6).
        /// </summary>
        public const int OwnerClearableDisputes = 2;
    }
}
