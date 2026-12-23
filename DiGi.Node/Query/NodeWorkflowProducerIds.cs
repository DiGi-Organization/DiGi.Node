using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the steps a step of a workflow takes an output of, through its inputs or its map. It is ready when all of them ended.
        /// </summary>
        /// <param name="nodeWorkflowStep">The step.</param>
        /// <returns>The ids of the steps, each once.</returns>
        public static List<string> NodeWorkflowProducerIds(this Classes.NodeWorkflowStep? nodeWorkflowStep)
        {
            IEnumerable<string?> bindings = (nodeWorkflowStep?.Inputs ?? []).Select(x => x.Binding).Append(nodeWorkflowStep?.Map?.Over);

            return [.. bindings.Select(x => Create.NodeWorkflowBinding(x)?.StepId).OfType<string>().Distinct(StringComparer.Ordinal)];
        }
    }
}
