using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how many elements a step runs over, as far as the parameters of the workflow tell it: one without a map, and the elements of the given artifacts for a map over a parameter.
        /// </summary>
        /// <param name="nodeWorkflowStep">The step.</param>
        /// <param name="parametersJson">The values of the parameters of the workflow.</param>
        /// <param name="nodeArtifactItems">The artifacts the parameters name, by their ids.</param>
        /// <returns>The number, or null when only an earlier step decides it.</returns>
        public static long? NodeWorkflowElementCount(this NodeWorkflowStep? nodeWorkflowStep, string? parametersJson, IReadOnlyDictionary<string, NodeArtifactItem>? nodeArtifactItems)
        {
            if (nodeWorkflowStep?.Map is not NodeWorkflowMap nodeWorkflowMap)
            {
                return 1;
            }

            if (DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowMap.Over) is not NodeWorkflowBinding nodeWorkflowBinding || nodeWorkflowBinding.Kind != DiGi.Node.Enums.NodeWorkflowBindingKind.Parameter)
            {
                return null;
            }

            return DiGi.Node.Query.NodeWorkflowArtifactIds(parametersJson, nodeWorkflowBinding.Name)?.Sum(x => nodeArtifactItems is not null && nodeArtifactItems.TryGetValue(x, out NodeArtifactItem? nodeArtifactItem) ? (long)nodeArtifactItem.ElementCount : 0);
        }
    }
}
