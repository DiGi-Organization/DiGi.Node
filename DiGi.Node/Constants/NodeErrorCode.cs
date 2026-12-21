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
    }
}
