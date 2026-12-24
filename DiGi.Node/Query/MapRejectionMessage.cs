using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the first rule the map of a manifest breaks (25 §5.2).
        /// </summary>
        /// <param name="packageMap">The map, or null when the package has none.</param>
        /// <param name="packagePorts_Output">The outputs of the package.</param>
        /// <returns>The broken rule, or null when there is no map or it keeps them all.</returns>
        public static string? MapRejectionMessage(this PackageMap? packageMap, IEnumerable<PackagePort>? packagePorts_Output)
        {
            if (packageMap is null)
            {
                return null;
            }

            bool hasOutput = false;
            foreach (PackagePort packagePort in packagePorts_Output ?? [])
            {
                hasOutput |= string.Equals(packagePort.Name, packageMap.Output, StringComparison.Ordinal)
                    && packagePort.Kind == NodeArtifactKind.File
                    && packagePort.Count == PackagePortCount.One
                    && packagePort.MediaTypes is { Count: 1 } mediaTypes
                    && mediaTypes[0] == Constants.MediaType.Csv;
            }

            if (!hasOutput)
            {
                return "The map names no output that is one file of text/csv";
            }

            List<PackageMapValue> packageMapValues = packageMap.Values ?? [];
            if (packageMapValues.Count is 0 or > Constants.Limit.MapValues)
            {
                return "The map has no value or more than 10";
            }

            HashSet<string> columns = new(StringComparer.Ordinal) { Constants.MapColumn.CountyId, Constants.MapColumn.Reference };
            foreach (PackageMapValue packageMapValue in packageMapValues)
            {
                if (!IsPortName(packageMapValue.Column) || !columns.Add(packageMapValue.Column!))
                {
                    return "A column of the map has no valid name, or one that is taken";
                }

                if (string.IsNullOrWhiteSpace(packageMapValue.Label))
                {
                    return "A value of the map has no label";
                }

                if (packageMapValue.Scale is not (PackageMapScale.Sequential or PackageMapScale.Diverging))
                {
                    return "The scale of a value of the map is missing or unknown";
                }
            }

            return null;
        }
    }
}
