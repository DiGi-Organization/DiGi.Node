using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The verdict whether a machine can run a package. Values are added, never renumbered.
    /// </summary>
    [Description("Node Fit")]
    public enum NodeFit
    {
        /// <summary>
        /// No verdict.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The machine meets the minimum and the recommendation.
        /// </summary>
        [Description("Fits")] Fits = 1,

        /// <summary>
        /// The machine meets the minimum, not the recommendation; the job may run.
        /// </summary>
        [Description("Below recommended")] BelowRecommended = 2,

        /// <summary>
        /// The machine is below a minimum; the claim never gives it the job.
        /// </summary>
        [Description("Does not fit")] DoesNotFit = 3,
    }
}
