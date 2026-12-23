namespace DiGi.Node.Runtime.Classes
{
    /// <summary>
    /// What a step package returns. It carries no outputs: those are added through <see cref="Interfaces.INodeStepContext"/>.
    /// <para>It is a plain class and not a DiGi object, because this assembly references nothing. Packages compile against it, so a released member never changes.</para>
    /// </summary>
    public sealed class NodeStepResult
    {
        private NodeStepResult(bool isSucceeded, string? summaryJson, string? message)
        {
            IsSucceeded = isSucceeded;
            SummaryJson = summaryJson;
            Message = message;
        }

        /// <summary>
        /// Gets the answer whether the step succeeded. The outputs of a failed step are not uploaded.
        /// </summary>
        public bool IsSucceeded { get; }

        /// <summary>
        /// Gets a short summary for the job details as JSON text, for example counts, or null.
        /// </summary>
        public string? SummaryJson { get; }

        /// <summary>
        /// Gets the message for the user that says why the step failed, or null.
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Creates the result of a step that succeeded.
        /// </summary>
        /// <param name="summaryJson">A short summary for the job details as JSON text, or null.</param>
        /// <returns>The result.</returns>
        public static NodeStepResult Succeeded(string? summaryJson = null)
        {
            return new NodeStepResult(true, summaryJson, null);
        }

        /// <summary>
        /// Creates the result of a step that failed.
        /// </summary>
        /// <param name="message">The message for the user that says why.</param>
        /// <returns>The result.</returns>
        public static NodeStepResult Failed(string? message)
        {
            return new NodeStepResult(false, null, message);
        }
    }
}
