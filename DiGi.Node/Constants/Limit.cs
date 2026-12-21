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
    }
}
