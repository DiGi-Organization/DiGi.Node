using DiGi.Node.Classes;
using DiGi.Node.WebAPI.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether a workflow has a trial (25 §3.3): its first mapped step runs over the output of a server source that can give a few elements.
        /// </summary>
        /// <param name="nodeWorkflow">The definition.</param>
        /// <param name="nodeServerSteps">The steps this server runs.</param>
        /// <returns>True when a trial can be run.</returns>
        public static bool IsNodeWorkflowTrialable(this NodeWorkflow? nodeWorkflow, IEnumerable<INodeServerStep>? nodeServerSteps)
        {
            List<NodeWorkflowStep> nodeWorkflowSteps = nodeWorkflow?.Steps ?? [];
            if (nodeWorkflowSteps.Find(x => x.Map is not null)?.Map is not NodeWorkflowMap nodeWorkflowMap)
            {
                return false;
            }

            string? stepId = DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowMap.Over)?.StepId;

            return nodeWorkflowSteps.Find(x => x.Id == stepId) is NodeWorkflowStep nodeWorkflowStep
                && (nodeServerSteps ?? []).OfType<INodeSourceServerStep>().Any(x => x.PackageManifest.Name == nodeWorkflowStep.PackageName && x.PackageManifest.Version == nodeWorkflowStep.PackageVersion);
        }
    }
}
