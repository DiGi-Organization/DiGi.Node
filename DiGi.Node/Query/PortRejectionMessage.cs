using DiGi.Node.Classes;
using System;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the first rule an input or output of a package breaks.
        /// </summary>
        /// <param name="packagePort">The port from the manifest.</param>
        /// <returns>The broken rule, or null when the port keeps them all.</returns>
        public static string? PortRejectionMessage(this PackagePort? packagePort)
        {
            if (!IsPortName(packagePort?.Name))
            {
                return "The name of an input or output is missing or not allowed";
            }

            if (packagePort!.Count is not (Enums.PackagePortCount.One or Enums.PackagePortCount.Many))
            {
                return "The count of an input or output is missing or unknown";
            }

            switch (packagePort.Kind)
            {
                case Enums.NodeArtifactKind.Object:
                    return packagePort.MediaTypes is null && packagePort.Types is { Count: > 0 } types && !types.Any(string.IsNullOrWhiteSpace) ? null : "An input or output for objects needs the full names of its types and no media types";

                case Enums.NodeArtifactKind.File:
                    return packagePort.Types is null && packagePort.MediaTypes is { Count: > 0 } mediaTypes && !mediaTypes.Any(string.IsNullOrWhiteSpace) ? null : "An input or output for files needs its media types and no type names";

                default:
                    return "The kind of an input or output is missing or unknown";
            }
        }

        /// <summary>
        /// Gets the reason why the artifacts of an output may not go into an input: another kind, or a type the input does not allow. The counts are not compared, because a map or a reduce changes them.
        /// </summary>
        /// <param name="packagePort_Output">The output that gives the artifacts.</param>
        /// <param name="packagePort_Input">The input that takes them. Only the input of a server step may allow every type, by naming none.</param>
        /// <returns>The reason, or null when every type of the output is allowed in the input.</returns>
        public static string? PortRejectionMessage(this PackagePort? packagePort_Output, PackagePort? packagePort_Input)
        {
            if (packagePort_Output is null || packagePort_Input is null)
            {
                return "The input or output is missing";
            }

            if (packagePort_Output.Kind != packagePort_Input.Kind)
            {
                return "One is for objects and the other for files";
            }

            bool isFile = packagePort_Input.Kind == Enums.NodeArtifactKind.File;
            if ((isFile ? packagePort_Input.MediaTypes : packagePort_Input.Types) is not { } names_Input)
            {
                return null;
            }

            // An output that names no type could give any, so it fits no input with a list.
            if ((isFile ? packagePort_Output.MediaTypes : packagePort_Output.Types) is not { Count: > 0 } names_Output)
            {
                return "The output does not say which types it gives";
            }

            string? name = names_Output.Find(x => !names_Input.Contains(x, isFile ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal));
            return name is null ? null : $"The type {name} is not allowed there";
        }
    }
}
