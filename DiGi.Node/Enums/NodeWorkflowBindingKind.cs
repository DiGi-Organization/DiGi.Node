using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What a binding of a workflow points to. Values are added, never renumbered.
    /// </summary>
    [Description("Node Workflow Binding Kind")]
    public enum NodeWorkflowBindingKind
    {
        /// <summary>
        /// Not known.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A parameter of the workflow: <c>$params.name</c>.
        /// </summary>
        [Description("Parameter")] Parameter = 1,

        /// <summary>
        /// The elements one job of a map takes: <c>$item</c>.
        /// </summary>
        [Description("Item")] Item = 2,

        /// <summary>
        /// The output of a step that runs once: <c>step.output</c>.
        /// </summary>
        [Description("Step output")] StepOutput = 3,

        /// <summary>
        /// The outputs of all jobs of a mapped step: <c>step.output[*]</c>.
        /// </summary>
        [Description("All step outputs")] AllStepOutputs = 4,
    }
}
