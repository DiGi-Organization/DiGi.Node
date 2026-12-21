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
    }
}
