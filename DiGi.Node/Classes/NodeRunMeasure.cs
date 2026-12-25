namespace DiGi.Node.Classes
{
    /// <summary>
    /// What one finished job of the caller measured, as the estimate reads it (25 §3.2).
    /// </summary>
    public class NodeRunMeasure
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunMeasure"/> class.
        /// </summary>
        /// <param name="cpuSeconds">The processor time the job used.</param>
        /// <param name="speedSingle">The single-thread score of the machine at that moment.</param>
        /// <param name="units">The work done in the step's own unit, or null when the step counts none.</param>
        /// <param name="elementCount">The elements the job worked on.</param>
        /// <param name="grantedThreads">The threads the job was given.</param>
        /// <param name="inputBytes">The bytes received, or null.</param>
        /// <param name="outputBytes">The bytes sent, or null.</param>
        public NodeRunMeasure(double cpuSeconds, int speedSingle, long? units, int elementCount, int grantedThreads, long? inputBytes = null, long? outputBytes = null)
        {
            CpuSeconds = cpuSeconds;
            SpeedSingle = speedSingle;
            Units = units;
            ElementCount = elementCount;
            GrantedThreads = grantedThreads;
            InputBytes = inputBytes;
            OutputBytes = outputBytes;
        }

        /// <summary>
        /// Gets the processor time the job used.
        /// </summary>
        public double CpuSeconds { get; }

        /// <summary>
        /// Gets the single-thread score of the machine at that moment.
        /// </summary>
        public int SpeedSingle { get; }

        /// <summary>
        /// Gets the work done in the step's own unit, or null.
        /// </summary>
        public long? Units { get; }

        /// <summary>
        /// Gets the elements the job worked on.
        /// </summary>
        public int ElementCount { get; }

        /// <summary>
        /// Gets the threads the job was given.
        /// </summary>
        public int GrantedThreads { get; }

        /// <summary>
        /// Gets the bytes received, or null.
        /// </summary>
        public long? InputBytes { get; }

        /// <summary>
        /// Gets the bytes sent, or null.
        /// </summary>
        public long? OutputBytes { get; }
    }
}
