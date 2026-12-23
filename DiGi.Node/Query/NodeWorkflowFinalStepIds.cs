using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the steps whose outputs are the result of a workflow: those no other step takes an output of.
        /// </summary>
        /// <param name="nodeWorkflow">The definition of the workflow.</param>
        /// <param name="stepIds_Unfinished">The steps that did not finish, or null. What such a step takes counts as a result too, so finished work of a failed workflow is not lost.</param>
        /// <returns>The ids of the steps, in the order of the definition.</returns>
        public static List<string> NodeWorkflowFinalStepIds(this Classes.NodeWorkflow? nodeWorkflow, IEnumerable<string>? stepIds_Unfinished = null)
        {
            HashSet<string> stepIds_Left = new(stepIds_Unfinished ?? [], StringComparer.Ordinal);
            HashSet<string> stepIds_Taken = new(StringComparer.Ordinal);

            List<Classes.NodeWorkflowStep> nodeWorkflowSteps = nodeWorkflow?.Steps ?? [];
            foreach (Classes.NodeWorkflowStep nodeWorkflowStep in nodeWorkflowSteps.Where(x => x.Id is not null && !stepIds_Left.Contains(x.Id)))
            {
                stepIds_Taken.UnionWith(nodeWorkflowStep.NodeWorkflowProducerIds());
            }

            return [.. nodeWorkflowSteps.Select(x => x.Id).OfType<string>().Where(x => !stepIds_Taken.Contains(x))];
        }
    }
}
