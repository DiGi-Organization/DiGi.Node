using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the storage a workflow may still need: the output limit of the package for each job that did not end and for each job a waiting step is known to make (18 §4.3).
        /// <para>A step whose number of jobs only an earlier step decides counts nothing here; its storage is reserved when it expands.</para>
        /// </summary>
        /// <param name="nodeWorkflow">The definition of the workflow.</param>
        /// <param name="packageManifests">The manifest of each step, by the id of the step.</param>
        /// <param name="parametersJson">The values of the parameters.</param>
        /// <param name="nodeArtifactItems">The artifacts the parameters name, by their ids.</param>
        /// <param name="nodeWorkflowStepStates">The stored steps, or null before the workflow is stored.</param>
        /// <returns>The storage in bytes.</returns>
        public static long NodeWorkflowReservedBytes(this NodeWorkflow? nodeWorkflow, IReadOnlyDictionary<string, PackageManifest>? packageManifests, string? parametersJson, IReadOnlyDictionary<string, NodeArtifactItem>? nodeArtifactItems, IReadOnlyDictionary<string, NodeWorkflowStepState>? nodeWorkflowStepStates = null)
        {
            long result = 0;
            foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflow?.Steps ?? [])
            {
                if (nodeWorkflowStep.Id is not string id || packageManifests is null || !packageManifests.TryGetValue(id, out PackageManifest? packageManifest))
                {
                    continue;
                }

                NodeWorkflowStepState? nodeWorkflowStepState = null;
                nodeWorkflowStepStates?.TryGetValue(id, out nodeWorkflowStepState);

                long jobCount = (nodeWorkflowStepState?.Status ?? NodeWorkflowStepStatus.Waiting) switch
                {
                    NodeWorkflowStepStatus.Waiting => nodeWorkflowStep.NodeWorkflowJobCount(nodeWorkflowStep.NodeWorkflowElementCount(parametersJson, nodeArtifactItems) ?? 0),
                    NodeWorkflowStepStatus.Running => nodeWorkflowStepState!.ActiveJobCount,
                    _ => 0,
                };

                result += jobCount * (packageManifest.Limits?.OutputMiB ?? 0) * 1024L * 1024L;
            }

            return result;
        }
    }
}
