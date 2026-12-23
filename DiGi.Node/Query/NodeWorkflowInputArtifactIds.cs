using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the ids of the artifacts a workflow is started with: those named by the parameters that an input or a map of a step is bound to.
        /// </summary>
        /// <param name="nodeWorkflow">The definition of the workflow.</param>
        /// <param name="parametersJson">The values of the parameters.</param>
        /// <returns>The ids, each once. A parameter that holds no id gives none.</returns>
        public static List<string> NodeWorkflowInputArtifactIds(this Classes.NodeWorkflow? nodeWorkflow, string? parametersJson)
        {
            return [.. (nodeWorkflow?.Steps ?? [])
                .SelectMany(x => (x.Inputs ?? []).Select(y => y.Binding).Append(x.Map?.Over))
                .Select(x => Create.NodeWorkflowBinding(x))
                .Where(x => x?.Kind == Enums.NodeWorkflowBindingKind.Parameter)
                .SelectMany(x => NodeWorkflowArtifactIds(parametersJson, x!.Name) ?? [])
                .Distinct(StringComparer.Ordinal)];
        }
    }
}
