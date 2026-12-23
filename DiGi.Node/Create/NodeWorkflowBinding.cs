using System;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Takes the text of a binding apart: <c>$params.name</c>, <c>$item</c>, <c>step.output</c> or <c>step.output[*]</c> (18 §5.1).
        /// </summary>
        /// <param name="binding">The text.</param>
        /// <returns>The binding, or null when the text has none of the four forms.</returns>
        public static Classes.NodeWorkflowBinding? NodeWorkflowBinding(string? binding)
        {
            const string parameterPrefix = "$params.";
            const string allSuffix = "[*]";

            if (binding is null)
            {
                return null;
            }

            if (binding == "$item")
            {
                return new Classes.NodeWorkflowBinding(Enums.NodeWorkflowBindingKind.Item, null, null);
            }

            if (binding.StartsWith(parameterPrefix, StringComparison.Ordinal))
            {
                string name = binding.Substring(parameterPrefix.Length);
                return DiGi.Node.Query.IsPortName(name) ? new Classes.NodeWorkflowBinding(Enums.NodeWorkflowBindingKind.Parameter, null, name) : null;
            }

            bool isAll = binding.EndsWith(allSuffix, StringComparison.Ordinal);
            string[] names = (isAll ? binding.Substring(0, binding.Length - allSuffix.Length) : binding).Split('.');
            if (names.Length != 2 || !DiGi.Node.Query.IsPortName(names[0]) || !DiGi.Node.Query.IsPortName(names[1]))
            {
                return null;
            }

            return new Classes.NodeWorkflowBinding(isAll ? Enums.NodeWorkflowBindingKind.AllStepOutputs : Enums.NodeWorkflowBindingKind.StepOutput, names[0], names[1]);
        }
    }
}
