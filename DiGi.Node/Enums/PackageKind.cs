using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What a package contains. Values are added, never renumbered.
    /// </summary>
    [Description("Package Kind")]
    public enum PackageKind
    {
        /// <summary>
        /// Not declared; the package is rejected.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A step of a workflow: typed inputs and outputs, no network.
        /// </summary>
        [Description("Step")] Step = 1,

        /// <summary>
        /// A task that sends its requests through the broker.
        /// </summary>
        [Description("Task")] Task = 2,

        /// <summary>
        /// Files other packages depend on; it has no entry point.
        /// </summary>
        [Description("Library")] Library = 3,

        /// <summary>
        /// Native files a step declares; it has no entry point.
        /// </summary>
        [Description("Tool")] Tool = 4,
    }
}
