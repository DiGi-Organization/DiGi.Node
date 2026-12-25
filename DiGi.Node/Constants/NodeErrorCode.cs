namespace DiGi.Node.Constants
{
    /// <summary>
    /// The stable codes of the failed answers of the DiGi Node web API. A code is part of the wire contract: it is added and never renamed.
    /// </summary>
    public static class NodeErrorCode
    {
        /// <summary>
        /// The database of the service does not answer, or is not configured (503).
        /// </summary>
        public const string DatabaseUnavailable = "DatabaseUnavailable";

        /// <summary>
        /// The node features are switched off, by the kill switch or by a stop of everything (503).
        /// </summary>
        public const string NodeServiceDisabled = "NodeServiceDisabled";

        /// <summary>
        /// The description of the current release is present but cannot be read (503).
        /// </summary>
        public const string ReleaseUnreadable = "ReleaseUnreadable";

        /// <summary>
        /// The pairing was not approved yet (400, the spelling of RFC 8628).
        /// </summary>
        public const string AuthorizationPending = "authorization_pending";

        /// <summary>
        /// The pairing token is polled too often (400, the spelling of RFC 8628).
        /// </summary>
        public const string SlowDown = "slow_down";

        /// <summary>
        /// The pairing code is no longer valid (400, the spelling of RFC 8628).
        /// </summary>
        public const string ExpiredToken = "expired_token";

        /// <summary>
        /// The account that owns the machine no longer exists (401).
        /// </summary>
        public const string NodeOwnerDeleted = "NodeOwnerDeleted";

        /// <summary>
        /// The action needs a sign-in with a password within the last hour (403).
        /// </summary>
        public const string SessionNotFresh = "SessionNotFresh";

        /// <summary>
        /// The action is not open to an AI model (403).
        /// </summary>
        public const string NotForModels = "NotForModels";

        /// <summary>
        /// The package version of the job is disabled (409).
        /// </summary>
        public const string PackageDisabled = "PackageDisabled";

        /// <summary>
        /// The tray is below the minimum version (426).
        /// </summary>
        public const string UpdateRequired = "UpdateRequired";

        /// <summary>
        /// The request body is structurally wrong: a missing or unreadable field (400).
        /// </summary>
        public const string InvalidRequest = "InvalidRequest";

        /// <summary>
        /// A signature, a challenge or a credential did not prove what it had to (401).
        /// </summary>
        public const string InvalidSignature = "InvalidSignature";

        /// <summary>
        /// The resource does not exist or is not the caller's (404).
        /// </summary>
        public const string NotFound = "NotFound";

        /// <summary>
        /// The state of the resource refuses the change (409).
        /// </summary>
        public const string Conflict = "Conflict";

        /// <summary>
        /// The body is over its limit (413).
        /// </summary>
        public const string PayloadTooLarge = "PayloadTooLarge";

        /// <summary>
        /// A limit of 04 §8 was reached (429); the answer carries <c>Retry-After</c>.
        /// </summary>
        public const string RateLimited = "RateLimited";

        /// <summary>
        /// The server is short of space for artifacts (503, 18 §4.6). An output of a job carries <c>Retry-After</c> and stays on the machine until then.
        /// </summary>
        public const string StorageFull = "StorageFull";

        /// <summary>
        /// The folder of the artifacts is not configured or cannot be read or written (503).
        /// </summary>
        public const string ArtifactsUnavailable = "ArtifactsUnavailable";

        /// <summary>
        /// The upload does not fit into the stored files the account may have (409, 18 §4.3). A job ends with the same reason.
        /// </summary>
        public const string QuotaExceeded = "QuotaExceeded";

        /// <summary>
        /// The outputs of the job are larger than its package says (409, 18 §3.2). The job ends with the same reason.
        /// </summary>
        public const string OutputLimitExceeded = "OutputLimitExceeded";

        /// <summary>
        /// The artifact is known, but its file is gone from the server (410, 05 §1.3).
        /// </summary>
        public const string FileMissing = "FileMissing";

        /// <summary>
        /// A step of the workflow would make more jobs than allowed (400, 18 §5.3).
        /// </summary>
        public const string FanOutLimitExceeded = "FanOutLimitExceeded";

        /// <summary>
        /// All AI models of the account are paused (403, 19 §3).
        /// </summary>
        public const string AiPaused = "AiPaused";

        /// <summary>
        /// The AI permissions of the account deny this (403, 19 §2).
        /// </summary>
        public const string AiDenied = "AiDenied";

        /// <summary>
        /// A token may not cancel this without asking; the user was told and can cancel it (403, 19 §5).
        /// </summary>
        public const string AskUser = "AskUser";

        /// <summary>
        /// A saved setup differs from the last time it ran, so nothing was started (409, 25 §6).
        /// </summary>
        public const string SetupDiffers = "SetupDiffers";
    }
}
