using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What an AI subject can be allowed to do (DiGi.Node documentation 19 §2).
    /// </summary>
    public enum NodePermissionAction
    {
        /// <summary>
        /// No action.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// See machines, scripts, jobs and events.
        /// </summary>
        [Description("See machines and jobs")] Read = 1,

        /// <summary>
        /// Run a signed DiGi script on the own machines.
        /// </summary>
        [Description("Run on own machines")] RunOnOwnMachines = 2,

        /// <summary>
        /// Run a signed DiGi script on a shared machine, or on any machine the user can use.
        /// </summary>
        [Description("Run on shared machines")] RunOnSharedMachines = 3,

        /// <summary>
        /// Cancel a job or workflow the subject created.
        /// </summary>
        [Description("Cancel its own jobs")] CancelOwnJob = 4,

        /// <summary>
        /// Cancel any other job or workflow of the user.
        /// </summary>
        [Description("Cancel other jobs")] CancelOtherJob = 5,

        /// <summary>
        /// Let a run change shared data. Never without asking.
        /// </summary>
        [Description("Change shared data")] ChangeSharedData = 6,

        /// <summary>
        /// Run a script the user or a model wrote. Never without asking.
        /// </summary>
        [Description("Run own scripts")] RunUnsignedScript = 7,
    }
}
