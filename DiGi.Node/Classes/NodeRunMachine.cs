namespace DiGi.Node.Classes
{
    /// <summary>
    /// A free machine as the estimate counts it: its speed and how many jobs of one step it runs at once (25 §3.2).
    /// </summary>
    public class NodeRunMachine
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunMachine"/> class.
        /// </summary>
        /// <param name="name">The name of the machine.</param>
        /// <param name="speedSingle">Its single-thread score.</param>
        /// <param name="threadsPerJob">The threads it gives one job of the step.</param>
        /// <param name="jobSlots">The jobs of the step it runs at once.</param>
        public NodeRunMachine(string? name, int speedSingle, int threadsPerJob, int jobSlots)
        {
            Name = name;
            SpeedSingle = speedSingle;
            ThreadsPerJob = threadsPerJob;
            JobSlots = jobSlots;
        }

        /// <summary>
        /// Gets the name of the machine.
        /// </summary>
        public string? Name { get; }

        /// <summary>
        /// Gets its single-thread score.
        /// </summary>
        public int SpeedSingle { get; }

        /// <summary>
        /// Gets the threads it gives one job of the step.
        /// </summary>
        public int ThreadsPerJob { get; }

        /// <summary>
        /// Gets the jobs of the step it runs at once.
        /// </summary>
        public int JobSlots { get; }
    }
}
