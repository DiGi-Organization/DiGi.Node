using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Checks the definition of a workflow against the manifests of its packages (18 §5): the steps and their packages, every binding with its types, the maps, the failure limits, and that the graph has no circle.
        /// <para>What a parameter holds is known only when somebody starts the workflow. The types of an artifact bound through <c>$params</c>, and whether it is a collection, are therefore checked there, with <see cref="PortRejectionMessage(PackagePort, PackagePort)"/>.</para>
        /// </summary>
        /// <param name="nodeWorkflow">The workflow.</param>
        /// <param name="packageManifests">The manifests of the packages and the server steps the workflow may use. A step whose package is not among them is refused.</param>
        /// <returns>The problems as short English sentences, each with the id of its step; an empty list means the definition is valid.</returns>
        public static List<string> NodeWorkflowErrors(this NodeWorkflow? nodeWorkflow, IEnumerable<PackageManifest>? packageManifests)
        {
            List<string> result = [];

            List<NodeWorkflowStep> nodeWorkflowSteps = nodeWorkflow?.Steps ?? [];
            if (nodeWorkflow is null || string.IsNullOrWhiteSpace(nodeWorkflow.Name) || string.IsNullOrWhiteSpace(nodeWorkflow.Version) || nodeWorkflowSteps.Count == 0)
            {
                result.Add("The workflow has no name, version or steps.");
                return result;
            }

            // The names of the parameters, from the schema of the workflow.
            HashSet<string> parameterNames = new(StringComparer.Ordinal);
            if (!string.IsNullOrWhiteSpace(nodeWorkflow.ParametersJson))
            {
                try
                {
                    using JsonDocument jsonDocument = JsonDocument.Parse(nodeWorkflow.ParametersJson!);
                    if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty("properties", out JsonElement jsonElement) && jsonElement.ValueKind == JsonValueKind.Object)
                    {
                        parameterNames.UnionWith(jsonElement.EnumerateObject().Select(x => x.Name));
                    }
                }
                catch (JsonException)
                {
                    result.Add("The parameter schema of the workflow cannot be read.");
                }
            }

            Dictionary<string, NodeWorkflowStep> dictionary_Step = new(StringComparer.Ordinal);
            Dictionary<string, PackageManifest> dictionary_Manifest = new(StringComparer.Ordinal);
            foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflowSteps)
            {
                string? id = nodeWorkflowStep.Id;
                if (!IsPortName(id))
                {
                    result.Add($"Step '{id}': the id is missing or not allowed.");
                    continue;
                }

                if (dictionary_Step.ContainsKey(id!))
                {
                    result.Add($"Step '{id}': the id is used twice.");
                    continue;
                }

                dictionary_Step[id!] = nodeWorkflowStep;

                PackageManifest? packageManifest = packageManifests?.FirstOrDefault(x => x is not null && string.Equals(x.Name, nodeWorkflowStep.PackageName, StringComparison.Ordinal) && string.Equals(x.Version, nodeWorkflowStep.PackageVersion, StringComparison.Ordinal));
                if (packageManifest is null || packageManifest.Kind != Enums.PackageKind.Step)
                {
                    result.Add($"Step '{id}': the package {nodeWorkflowStep.PackageName}@{nodeWorkflowStep.PackageVersion} is unknown or is not a step.");
                    continue;
                }

                if (nodeWorkflowStep.Map is not null && IsServerStepName(packageManifest.Name))
                {
                    result.Add($"Step '{id}': a server step runs once and takes no map.");
                }

                dictionary_Manifest[id!] = packageManifest;
            }

            // The values of all maps of a workflow are offered together (25 §5.2).
            if (dictionary_Manifest.Values.SelectMany(x => x.Map?.Values ?? []).Select(x => x.Column).Distinct(StringComparer.Ordinal).Count() > Constants.Limit.MapValues)
            {
                result.Add($"The maps of the steps declare more than {Constants.Limit.MapValues} values.");
            }

            Dictionary<string, HashSet<string>> dictionary_Producer = dictionary_Step.Keys.ToDictionary(x => x, x => new HashSet<string>(StringComparer.Ordinal), StringComparer.Ordinal);
            foreach (KeyValuePair<string, NodeWorkflowStep> keyValuePair in dictionary_Step)
            {
                string id = keyValuePair.Key;
                NodeWorkflowStep nodeWorkflowStep = keyValuePair.Value;
                NodeWorkflowMap? nodeWorkflowMap = nodeWorkflowStep.Map;

                if (nodeWorkflowMap?.BatchSize is < 1)
                {
                    result.Add($"Step '{id}': the batch size must be at least 1.");
                }

                if (!string.IsNullOrWhiteSpace(nodeWorkflowStep.ParametersJson))
                {
                    try
                    {
                        using JsonDocument jsonDocument = JsonDocument.Parse(nodeWorkflowStep.ParametersJson!);
                        if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
                        {
                            result.Add($"Step '{id}': the parameters are not a JSON object.");
                        }

                        Queue<JsonElement> queue_Element = new([jsonDocument.RootElement]);
                        while (queue_Element.Count > 0)
                        {
                            JsonElement jsonElement = queue_Element.Dequeue();
                            switch (jsonElement.ValueKind)
                            {
                                case JsonValueKind.Object:
                                    foreach (JsonProperty jsonProperty in jsonElement.EnumerateObject())
                                    {
                                        queue_Element.Enqueue(jsonProperty.Value);
                                    }

                                    break;

                                case JsonValueKind.Array:
                                    foreach (JsonElement jsonElement_Item in jsonElement.EnumerateArray())
                                    {
                                        queue_Element.Enqueue(jsonElement_Item);
                                    }

                                    break;

                                case JsonValueKind.String:
                                    string text = jsonElement.GetString()!;
                                    if (text.StartsWith("$params.", StringComparison.Ordinal) && !parameterNames.Contains(text.Substring("$params.".Length)))
                                    {
                                        result.Add($"Step '{id}': the workflow has no parameter for {text}.");
                                    }

                                    break;
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        result.Add($"Step '{id}': the parameters are not a JSON object.");
                    }
                }

                // The collection of the map comes first, because $item takes its types from it.
                List<(PackagePort? Input, string? Binding)> bindings = [];
                if (nodeWorkflowMap is not null)
                {
                    bindings.Add((null, nodeWorkflowMap.Over));
                }

                List<PackagePort> packagePorts_Input = dictionary_Manifest.TryGetValue(id, out PackageManifest? packageManifest) ? packageManifest.Inputs ?? [] : [];
                HashSet<string> inputNames = new(StringComparer.Ordinal);
                foreach (NodeWorkflowInput nodeWorkflowInput in nodeWorkflowStep.Inputs ?? [])
                {
                    if (!inputNames.Add(nodeWorkflowInput.Name ?? string.Empty))
                    {
                        result.Add($"Step '{id}': the input '{nodeWorkflowInput.Name}' is bound twice.");
                        continue;
                    }

                    PackagePort? packagePort_Input = packagePorts_Input.Find(x => string.Equals(x.Name, nodeWorkflowInput.Name, StringComparison.Ordinal));
                    if (packagePort_Input is null)
                    {
                        if (packageManifest is not null)
                        {
                            result.Add($"Step '{id}': the package has no input '{nodeWorkflowInput.Name}'.");
                        }

                        // The binding still counts for the search for circles.
                        packagePort_Input = new PackagePort(nodeWorkflowInput.Name, Enums.NodeArtifactKind.Undefined, Enums.PackagePortCount.Undefined, null, null);
                    }

                    bindings.Add((packagePort_Input, nodeWorkflowInput.Binding));
                }

                foreach (PackagePort packagePort in packagePorts_Input.Where(x => !inputNames.Contains(x.Name ?? string.Empty)))
                {
                    result.Add($"Step '{id}': the input '{packagePort.Name}' is not bound.");
                }

                PackagePort? packagePort_Item = null;
                foreach ((PackagePort? packagePort_Input, string? binding) in bindings)
                {
                    bool isMap = packagePort_Input is null;
                    string label = isMap ? "the map" : $"the input '{packagePort_Input!.Name}'";

                    NodeWorkflowBinding? nodeWorkflowBinding = Create.NodeWorkflowBinding(binding);
                    if (nodeWorkflowBinding is null)
                    {
                        result.Add($"Step '{id}': the binding '{binding}' of {label} cannot be read.");
                        continue;
                    }

                    PackagePort? packagePort_Output;
                    bool isMany;
                    switch (nodeWorkflowBinding.Kind)
                    {
                        case Enums.NodeWorkflowBindingKind.Parameter:
                            if (!parameterNames.Contains(nodeWorkflowBinding.Name!))
                            {
                                result.Add($"Step '{id}': the workflow has no parameter for the binding '{binding}' of {label}.");
                            }

                            continue;

                        case Enums.NodeWorkflowBindingKind.Item:
                            if (isMap || nodeWorkflowMap is null)
                            {
                                result.Add($"Step '{id}': $item in {label} has no map to take an element from.");
                                continue;
                            }

                            packagePort_Output = packagePort_Item;
                            isMany = nodeWorkflowMap.BatchSize > 1;
                            break;

                        default:
                            string stepId = nodeWorkflowBinding.StepId!;
                            if (!dictionary_Step.TryGetValue(stepId, out NodeWorkflowStep? nodeWorkflowStep_Producer))
                            {
                                result.Add($"Step '{id}': the binding '{binding}' of {label} names an unknown step.");
                                continue;
                            }

                            dictionary_Producer[id].Add(stepId);

                            bool isAll = nodeWorkflowBinding.Kind == Enums.NodeWorkflowBindingKind.AllStepOutputs;
                            if (isAll != (nodeWorkflowStep_Producer.Map is not null))
                            {
                                result.Add(isAll ? $"Step '{id}': the binding '{binding}' of {label} takes all outputs of a step that runs once." : $"Step '{id}': the binding '{binding}' of {label} must end with [*], because the step '{stepId}' runs several times.");
                                continue;
                            }

                            // An unknown package has been reported at its own step.
                            if (!dictionary_Manifest.TryGetValue(stepId, out PackageManifest? packageManifest_Producer))
                            {
                                continue;
                            }

                            packagePort_Output = packageManifest_Producer.Outputs?.Find(x => string.Equals(x.Name, nodeWorkflowBinding.Name, StringComparison.Ordinal));
                            if (packagePort_Output is null)
                            {
                                result.Add($"Step '{id}': the binding '{binding}' of {label} names an unknown output.");
                                continue;
                            }

                            isMany = isAll || packagePort_Output.Count == Enums.PackagePortCount.Many;
                            break;
                    }

                    if (isMap)
                    {
                        if (isMany)
                        {
                            packagePort_Item = packagePort_Output;
                        }
                        else
                        {
                            result.Add($"Step '{id}': the map runs over '{binding}', which is not a collection.");
                        }

                        continue;
                    }

                    // Without a kind the input is unknown and has been reported; without an output the map is wrong or runs over a parameter.
                    if (packagePort_Input!.Kind == Enums.NodeArtifactKind.Undefined)
                    {
                        continue;
                    }

                    if (isMany && packagePort_Input.Count == Enums.PackagePortCount.One)
                    {
                        result.Add($"Step '{id}': the binding '{binding}' gives several to {label}, which takes one.");
                    }

                    if (packagePort_Output is not null && packagePort_Output.PortRejectionMessage(packagePort_Input) is string message)
                    {
                        result.Add($"Step '{id}': the binding '{binding}' does not fit {label}. {message}.");
                    }
                }
            }

            HashSet<string> stepIds = new(StringComparer.Ordinal);
            foreach (NodeWorkflowFailurePolicy nodeWorkflowFailurePolicy in nodeWorkflow.FailurePolicies ?? [])
            {
                string? id = nodeWorkflowFailurePolicy.StepId;
                if (id is null || !dictionary_Step.TryGetValue(id, out NodeWorkflowStep? nodeWorkflowStep) || nodeWorkflowStep.Map is null)
                {
                    result.Add($"Step '{id}': a failure limit needs a step with a map.");
                    continue;
                }

                if (!stepIds.Add(id))
                {
                    result.Add($"Step '{id}': the failure limit is given twice.");
                }

                if ((nodeWorkflowFailurePolicy.MaxFailed is null) == (nodeWorkflowFailurePolicy.MaxFailedPercent is null))
                {
                    result.Add($"Step '{id}': exactly one of the two failure limits must be set.");
                }
                else if (nodeWorkflowFailurePolicy.MaxFailed is < 0 || nodeWorkflowFailurePolicy.MaxFailedPercent is < 1 or > 100)
                {
                    result.Add($"Step '{id}': the failure limit is out of range.");
                }
            }

            // Steps whose producers are all gone are taken away until none is left. What remains is a circle, or waits for one.
            while (dictionary_Producer.FirstOrDefault(x => x.Value.Count == 0).Key is string id_Free)
            {
                dictionary_Producer.Remove(id_Free);
                foreach (HashSet<string> producers in dictionary_Producer.Values)
                {
                    producers.Remove(id_Free);
                }
            }

            result.AddRange(dictionary_Producer.Keys.OrderBy(x => x, StringComparer.Ordinal).Select(x => $"Step '{x}': it waits for itself, directly or through other steps."));
            return result;
        }
    }
}
