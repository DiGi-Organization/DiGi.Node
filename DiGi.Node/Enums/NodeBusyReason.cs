using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Why a node in the state <see cref="NodeState.Busy"/> claims nothing. Values are added, never renumbered.
    /// </summary>
    [Description("Node Busy Reason")]
    public enum NodeBusyReason
    {
        /// <summary>
        /// The node is not busy, or gave no reason.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The reservations or the job limit leave no room for any job.
        /// </summary>
        [Description("Budget full")] BudgetFull = 1,

        /// <summary>
        /// Another Windows profile on the same PC runs jobs or is due its turn.
        /// </summary>
        [Description("Other Windows user")] OtherWindowsUser = 2,

        /// <summary>
        /// The available memory is below the limit set in the tray.
        /// </summary>
        [Description("Low memory")] LowMemory = 3,

        /// <summary>
        /// The node works only when idle, and somebody uses the PC.
        /// </summary>
        [Description("User active")] UserActive = 4,

        /// <summary>
        /// The PC is on battery, and running on battery is switched off.
        /// </summary>
        [Description("On battery")] OnBattery = 5,
    }
}
