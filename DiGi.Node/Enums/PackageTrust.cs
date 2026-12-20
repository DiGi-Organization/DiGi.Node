using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Who signed a package, which decides what it may ask for. Values are added, never renumbered.
    /// </summary>
    [Description("Package Trust")]
    public enum PackageTrust
    {
        /// <summary>
        /// Not declared; the package is rejected.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Signed with the release key.
        /// </summary>
        [Description("System")] System = 1,

        /// <summary>
        /// Signed with the server key on behalf of an account.
        /// </summary>
        [Description("User")] User = 2,
    }
}
