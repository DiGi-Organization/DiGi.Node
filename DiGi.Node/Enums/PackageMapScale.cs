using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// How the values of a map are coloured. Values are added, never renumbered.
    /// </summary>
    [Description("Package Map Scale")]
    public enum PackageMapScale
    {
        /// <summary>
        /// Not declared; refused.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// From low to high.
        /// </summary>
        [Description("Sequential")] Sequential = 1,

        /// <summary>
        /// Away from a middle in both directions, for differences.
        /// </summary>
        [Description("Diverging")] Diverging = 2,
    }
}
