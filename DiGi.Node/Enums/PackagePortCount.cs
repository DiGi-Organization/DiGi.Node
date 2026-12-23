using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// How many objects or files a port of a step takes or gives. Values are added, never renumbered.
    /// </summary>
    [Description("Package Port Count")]
    public enum PackagePortCount
    {
        /// <summary>
        /// Not declared; refused.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Exactly one.
        /// </summary>
        [Description("One")] One = 1,

        /// <summary>
        /// Any number, zero included: a collection.
        /// </summary>
        [Description("Many")] Many = 2,
    }
}
