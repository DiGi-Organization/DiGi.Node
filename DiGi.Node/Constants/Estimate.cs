namespace DiGi.Node.Constants
{
    /// <summary>
    /// The fixed values of the estimate of a run (25 §3.2, D127).
    /// </summary>
    public static class Estimate
    {
        /// <summary>
        /// The fewest finished jobs an estimate is made from.
        /// </summary>
        public const int MeasureCountMin = 3;

        /// <summary>
        /// The most finished jobs an estimate is made from, the newest.
        /// </summary>
        public const int MeasureCountMax = 200;

        /// <summary>
        /// Claims with different granted threads disagree when the median work per unit of one group is this many times that of another; the range then covers both.
        /// </summary>
        public const double DisagreementRatio = 1.25;

        /// <summary>
        /// The step a bound under an hour is rounded to, in seconds.
        /// </summary>
        public const int ShortStepSeconds = 5 * 60;

        /// <summary>
        /// The step a bound of an hour or more is rounded to, in seconds.
        /// </summary>
        public const int LongStepSeconds = 10 * 60;
    }
}
