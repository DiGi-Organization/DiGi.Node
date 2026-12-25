using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What differs between a saved setup and the last time it ran (25 §6, D130). Any of them keeps the setup from starting at once.
    /// </summary>
    [Description("Node Run Setup Change")]
    public enum NodeRunSetupChange
    {
        /// <summary>
        /// No change.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A newer version of the script is enabled.
        /// </summary>
        [Description("New Version")] NewVersion = 1,

        /// <summary>
        /// The saved parameters no longer fit the schema.
        /// </summary>
        [Description("Parameters")] Parameters = 2,

        /// <summary>
        /// The machine is gone, below the minimum or closed to the script.
        /// </summary>
        [Description("Machine")] Machine = 3,

        /// <summary>
        /// An input file is no longer stored.
        /// </summary>
        [Description("Input File")] InputFile = 4,

        /// <summary>
        /// The account may write shared data now and could not before, or the other way round.
        /// </summary>
        [Description("Shared Data")] SharedData = 5,

        /// <summary>
        /// No version of the script can be run.
        /// </summary>
        [Description("Unavailable")] Unavailable = 6,
    }
}
