using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The sandbox a package runs in. Part of the signed manifest, so no server value can lower it. Values are added, never renumbered.
    /// </summary>
    [Description("Node Sandbox Mode")]
    public enum NodeSandboxMode
    {
        /// <summary>
        /// Not declared; the package is rejected.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A plain AppContainer.
        /// </summary>
        [Description("AppContainer")] AppContainer = 1,

        /// <summary>
        /// A less privileged AppContainer, the default for a new package.
        /// </summary>
        [Description("LPAC")] Lpac = 2,
    }
}
