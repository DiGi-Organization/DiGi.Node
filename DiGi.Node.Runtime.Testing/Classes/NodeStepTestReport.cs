namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// One progress report of a step.
    /// </summary>
    public class NodeStepTestReport
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestReport"/> class.
        /// </summary>
        /// <param name="current">The number of finished units.</param>
        /// <param name="total">The number of all units, or null.</param>
        /// <param name="message">The message for the user, or null.</param>
        public NodeStepTestReport(long current, long? total, string? message)
        {
            Current = current;
            Total = total;
            Message = message;
        }

        /// <summary>
        /// Gets the number of finished units.
        /// </summary>
        public long Current { get; }

        /// <summary>
        /// Gets the message for the user, or null.
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Gets the number of all units, or null.
        /// </summary>
        public long? Total { get; }
    }
}
