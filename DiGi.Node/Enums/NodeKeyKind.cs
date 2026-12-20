using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Where a machine keeps its node key. The report of the tray itself, not verified, so it never grants anything. Values are added, never renumbered.
    /// </summary>
    [Description("Node Key Kind")]
    public enum NodeKeyKind
    {
        /// <summary>
        /// Not reported.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The software key storage of Windows.
        /// </summary>
        [Description("Software")] Software = 1,

        /// <summary>
        /// The TPM of the machine.
        /// </summary>
        [Description("TPM")] Tpm = 2,
    }
}
