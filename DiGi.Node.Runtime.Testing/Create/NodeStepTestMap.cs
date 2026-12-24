using DiGi.Node.Runtime.Testing.Classes;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DiGi.Node.Runtime.Testing
{
    public static partial class Create
    {
        /// <summary>
        /// Makes the content of a <c>map</c> output, as a fixture or as the expected answer of a step.
        /// </summary>
        /// <param name="columns">The names of the value columns, 1 to 10, each once.</param>
        /// <param name="nodeStepTestMapRows">The rows, each with a finite value for every column and a key of its own.</param>
        /// <returns>The map, or null when it breaks one of these rules, or a text holds a comma, a quote or a line break.</returns>
        public static NodeStepTestMap? NodeStepTestMap(IEnumerable<string>? columns, IEnumerable<NodeStepTestMapRow>? nodeStepTestMapRows)
        {
            if (columns is null || nodeStepTestMapRows is null)
            {
                return null;
            }

            static bool IsText(string? text) => !string.IsNullOrWhiteSpace(text) && text.IndexOfAny([',', '"', '\r', '\n']) < 0;

            NodeStepTestMap result = new(columns, nodeStepTestMapRows);
            HashSet<string> names = [Constants.Map.CountyId, Constants.Map.Reference];
            if (result.Columns.Count is 0 or > Constants.Map.Values || !result.Columns.All(x => IsText(x) && names.Add(x)))
            {
                return null;
            }

            HashSet<(int CountyId, string Reference)> keys = [];
            return result.Rows.All(x => IsText(x.Reference) && keys.Add((x.CountyId, x.Reference)) && x.Values.Count == result.Columns.Count && x.Values.All(double.IsFinite)) ? result : null;
        }

        /// <summary>
        /// Reads the text of a <c>map</c> output, for a test of what a step wrote. The numbers are read in invariant culture.
        /// </summary>
        /// <param name="text">The text, as <c>text/csv</c> with a header.</param>
        /// <returns>The map, or null when the text is not one that keeps the rules of <see cref="NodeStepTestMap(IEnumerable{string}?, IEnumerable{NodeStepTestMapRow}?)"/>.</returns>
        public static NodeStepTestMap? NodeStepTestMap(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            List<string[]> lines = [.. text.ReplaceLineEndings("\n").Split('\n').Select(x => x.Split(','))];
            if (lines[^1] is [""])
            {
                lines.RemoveAt(lines.Count - 1);
            }

            if (lines.Count == 0 || lines[0] is not [Constants.Map.CountyId, Constants.Map.Reference, .. string[] columns])
            {
                return null;
            }

            List<NodeStepTestMapRow> nodeStepTestMapRows = [];
            foreach (string[] line in lines.Skip(1))
            {
                if (line.Length != columns.Length + 2 || !int.TryParse(line[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int countyId))
                {
                    return null;
                }

                double[] values = new double[columns.Length];
                for (int i = 0; i < values.Length; i++)
                {
                    if (!double.TryParse(line[i + 2], NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out values[i]))
                    {
                        return null;
                    }
                }

                nodeStepTestMapRows.Add(new NodeStepTestMapRow(countyId, line[1], values));
            }

            return NodeStepTestMap(columns, nodeStepTestMapRows);
        }
    }
}
