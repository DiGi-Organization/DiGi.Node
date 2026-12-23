using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Checks the values a workflow is started with against its steps: the artifacts a parameter names against the inputs they go to, and the parameters of each step against the schema of its package.
        /// <para>The definition itself is checked by <c>NodeWorkflowErrors</c>, which cannot know the values.</para>
        /// </summary>
        /// <param name="nodeWorkflow">The definition, already found valid.</param>
        /// <param name="packageManifests">The manifest of each step, by the id of the step.</param>
        /// <param name="parametersJson">The values of the parameters.</param>
        /// <param name="nodeArtifactItems">The artifacts the parameters name, by their ids.</param>
        /// <returns>The problems, each a sentence for the user, or an empty list.</returns>
        public static List<string> NodeWorkflowInputErrors(this NodeWorkflow? nodeWorkflow, IReadOnlyDictionary<string, PackageManifest>? packageManifests, string? parametersJson, IReadOnlyDictionary<string, NodeArtifactItem>? nodeArtifactItems)
        {
            List<string> result = [];

            foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflow?.Steps ?? [])
            {
                if (nodeWorkflowStep.Id is not string id || packageManifests is null || !packageManifests.TryGetValue(id, out PackageManifest? packageManifest))
                {
                    result.Add($"Step '{nodeWorkflowStep.Id}': its package is unknown.");
                    continue;
                }

                if (DiGi.Node.Query.NodeWorkflowStepParametersJson(nodeWorkflowStep.ParametersJson, parametersJson) is not string parametersJson_Step)
                {
                    result.Add($"Step '{id}': its parameters cannot be read.");
                }
                else
                {
                    result.AddRange(DiGi.Node.Query.ParameterErrors(parametersJson_Step, packageManifest.ParametersJson).Select(x => $"Step '{id}': {x}"));
                }

                List<(string? Binding, PackagePort PackagePort, bool IsElement)> bindings = [];
                foreach (NodeWorkflowInput nodeWorkflowInput in nodeWorkflowStep.Inputs ?? [])
                {
                    if (packageManifest.Inputs?.Find(x => string.Equals(x.Name, nodeWorkflowInput.Name, StringComparison.Ordinal)) is not PackagePort packagePort)
                    {
                        continue;
                    }

                    // An input that takes the elements of the map gets what the map runs over.
                    bool isElement = DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowInput.Binding)?.Kind == NodeWorkflowBindingKind.Item;
                    bindings.Add((isElement ? nodeWorkflowStep.Map?.Over : nodeWorkflowInput.Binding, packagePort, isElement));
                }

                foreach ((string? binding, PackagePort packagePort, bool isElement) in bindings)
                {
                    if (DiGi.Node.Create.NodeWorkflowBinding(binding) is not NodeWorkflowBinding nodeWorkflowBinding || nodeWorkflowBinding.Kind != NodeWorkflowBindingKind.Parameter)
                    {
                        continue;
                    }

                    string label = $"Step '{id}': the parameter '{nodeWorkflowBinding.Name}'";
                    if (DiGi.Node.Query.NodeWorkflowArtifactIds(parametersJson, nodeWorkflowBinding.Name) is not List<string> sha256s)
                    {
                        result.Add($"{label} must hold the id of an artifact.");
                        continue;
                    }

                    List<NodeArtifactItem> nodeArtifactItems_Input = [];
                    foreach (string sha256 in sha256s)
                    {
                        if (nodeArtifactItems is not null && nodeArtifactItems.TryGetValue(sha256, out NodeArtifactItem? nodeArtifactItem))
                        {
                            nodeArtifactItems_Input.Add(nodeArtifactItem);
                        }
                    }

                    if (nodeArtifactItems_Input.Count != sha256s.Count)
                    {
                        result.Add($"{label} names an unknown artifact.");
                        continue;
                    }

                    if (packagePort.Kind != NodeArtifactKind.Undefined && nodeArtifactItems_Input.Exists(x => x.Kind != packagePort.Kind))
                    {
                        result.Add($"{label} must name {(packagePort.Kind == NodeArtifactKind.File ? "files" : "objects")}.");
                        continue;
                    }

                    // An input without a kind, which only a server step may have, takes everything.
                    bool isAllowed = packagePort.Kind == NodeArtifactKind.Undefined || (packagePort.Kind == NodeArtifactKind.File
                        ? nodeArtifactItems_Input.TrueForAll(x => packagePort.MediaTypes?.Contains(x.MediaType!, StringComparer.OrdinalIgnoreCase) == true)
                        : nodeArtifactItems_Input.TrueForAll(x => x.TypeNames?.All(y => packagePort.Types?.Contains(y, StringComparer.Ordinal) == true) != false));
                    if (!isAllowed)
                    {
                        result.Add($"{label} names an artifact of a type that the input '{packagePort.Name}' does not take.");
                        continue;
                    }

                    if (!isElement && packagePort.Count == PackagePortCount.One && nodeArtifactItems_Input.Sum(x => (long)x.ElementCount) != 1)
                    {
                        result.Add($"{label} must name exactly one element.");
                    }
                }
            }

            return result;
        }
    }
}
