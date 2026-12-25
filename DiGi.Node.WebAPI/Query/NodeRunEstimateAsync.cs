using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using DiGi.Node.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Estimates a run of a workflow (25 §3.2): the amount of work from the count of each source a mapped step runs over, and the time from the caller's own finished jobs of each step's package and version.
        /// <para>Only the steps machines run count; the server's own steps take no machine. A mapped step over anything but a countable source or the artifacts of a parameter has an unknown amount.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="userId">The account that would start the run.</param>
        /// <param name="nodeWorkflow">The definition.</param>
        /// <param name="packageManifests">The package of each step, by its id.</param>
        /// <param name="parametersJson">The parameters of the run.</param>
        /// <param name="nodeArtifactItems">The artifacts the parameters name.</param>
        /// <param name="nodeServerSteps">The steps this server runs.</param>
        /// <param name="func_NodeRunMachines">Gives the free machines of a step's package.</param>
        /// <param name="isCountedWithoutMeasures">True to count the work also when no step has enough finished jobs for a time.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The estimate; null when no step runs on a machine, when nothing can be estimated and counting was not asked for, or when the database does not answer.</returns>
        public static async Task<NodeRunEstimate?> NodeRunEstimateAsync(
            this NodePostgreSQLConverter nodePostgreSQLConverter,
            int userId,
            NodeWorkflow nodeWorkflow,
            IReadOnlyDictionary<string, PackageManifest> packageManifests,
            string parametersJson,
            IReadOnlyDictionary<string, NodeArtifactItem> nodeArtifactItems,
            IEnumerable<INodeServerStep> nodeServerSteps,
            Func<PackageManifest, List<NodeRunMachine>> func_NodeRunMachines,
            bool isCountedWithoutMeasures,
            CancellationToken cancellationToken = default)
        {
            List<NodeWorkflowStep> nodeWorkflowSteps = nodeWorkflow.Steps ?? [];
            List<(NodeWorkflowStep NodeWorkflowStep, PackageManifest PackageManifest, List<NodeRunMeasure> Measures)> steps = [];
            foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflowSteps)
            {
                if (!packageManifests.TryGetValue(nodeWorkflowStep.Id!, out PackageManifest? packageManifest) || DiGi.Node.Query.IsServerStepName(packageManifest.Name))
                {
                    continue;
                }

                List<NodeRunMeasure>? nodeRunMeasures = await nodePostgreSQLConverter.NodeRunMeasuresAsync(userId, packageManifest.Name, packageManifest.Version, cancellationToken: cancellationToken);
                if (nodeRunMeasures is null)
                {
                    return null;
                }

                steps.Add((nodeWorkflowStep, packageManifest, nodeRunMeasures));
            }

            if (steps.Count == 0 || (!isCountedWithoutMeasures && steps.Exists(x => x.Measures.Count < DiGi.Node.Constants.Estimate.MeasureCountMin)))
            {
                return null;
            }

            List<NodeRunStep> nodeRunSteps = [];
            foreach ((NodeWorkflowStep nodeWorkflowStep, PackageManifest packageManifest, List<NodeRunMeasure> nodeRunMeasures) in steps)
            {
                int? elementCount = 1;
                long? unitCount = null;
                if (nodeWorkflowStep.Map is NodeWorkflowMap nodeWorkflowMap)
                {
                    elementCount = null;
                    NodeWorkflowBinding? nodeWorkflowBinding = DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowMap.Over);
                    if (nodeWorkflowBinding?.Kind == NodeWorkflowBindingKind.Parameter)
                    {
                        elementCount = (DiGi.Node.Query.NodeWorkflowArtifactIds(parametersJson, nodeWorkflowBinding.Name) ?? []).Sum(x => nodeArtifactItems.TryGetValue(x, out NodeArtifactItem? nodeArtifactItem) ? nodeArtifactItem.ElementCount : 0);
                    }
                    else if (nodeWorkflowSteps.Find(x => x.Id == nodeWorkflowBinding?.StepId) is NodeWorkflowStep nodeWorkflowStep_Source
                        && nodeServerSteps.OfType<INodeSourceServerStep>().FirstOrDefault(x => x.PackageManifest.Name == nodeWorkflowStep_Source.PackageName && x.PackageManifest.Version == nodeWorkflowStep_Source.PackageVersion) is INodeSourceServerStep nodeSourceServerStep)
                    {
                        NodeSourceCount? nodeSourceCount = await nodeSourceServerStep.CountAsync(DiGi.Node.Query.NodeWorkflowStepParametersJson(nodeWorkflowStep_Source.ParametersJson, parametersJson) ?? "{}", cancellationToken);
                        elementCount = nodeSourceCount?.ElementCount;
                        unitCount = nodeSourceCount?.UnitCount;
                    }
                }

                int? jobCount = elementCount is int count ? (int)Math.Min(int.MaxValue, DiGi.Node.PostgreSQL.Query.NodeWorkflowJobCount(nodeWorkflowStep, count)) : null;
                nodeRunSteps.Add(new NodeRunStep(jobCount, elementCount, unitCount, nodeRunMeasures, func_NodeRunMachines(packageManifest)));
            }

            return DiGi.Node.Query.NodeRunEstimate(nodeRunSteps);
        }
    }
}
