using System.ComponentModel;

namespace DiGi.Node.Runtime.Enums
{
    /// <summary>
    /// The level of a log line a job writes. Values are added, never renumbered.
    /// </summary>
    [Description("Node Log Level")]
    public enum NodeLogLevel
    {
        /// <summary>
        /// Not declared; written as <see cref="Information"/>.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Detail for the author of the package.
        /// </summary>
        [Description("Debug")] Debug = 1,

        /// <summary>
        /// Normal progress.
        /// </summary>
        [Description("Information")] Information = 2,

        /// <summary>
        /// Something unexpected the job can continue after.
        /// </summary>
        [Description("Warning")] Warning = 3,

        /// <summary>
        /// A failure.
        /// </summary>
        [Description("Error")] Error = 4,
    }
}
