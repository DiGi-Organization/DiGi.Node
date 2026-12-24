using DiGi.Node.Runtime.Testing.Classes;
using System.Globalization;
using System.Linq;
using System.Text;

namespace DiGi.Node.Runtime.Testing
{
    public static partial class Convert
    {
        /// <summary>
        /// Converts a map to its text: a header with <c>countyId</c>, <c>reference</c> and the value columns, and a line per row, the numbers in invariant culture.
        /// </summary>
        /// <param name="nodeStepTestMap">The map. This value can be null.</param>
        /// <returns>The text as <c>text/csv</c>, or null when the map is null.</returns>
        public static string? ToSystem_String(this NodeStepTestMap? nodeStepTestMap)
        {
            if (nodeStepTestMap is null)
            {
                return null;
            }

            StringBuilder stringBuilder = new();
            stringBuilder.AppendJoin(',', [Constants.Map.CountyId, Constants.Map.Reference, .. nodeStepTestMap.Columns]).Append('\n');
            foreach (NodeStepTestMapRow nodeStepTestMapRow in nodeStepTestMap.Rows)
            {
                stringBuilder.AppendJoin(',', [nodeStepTestMapRow.CountyId.ToString(CultureInfo.InvariantCulture), nodeStepTestMapRow.Reference, .. nodeStepTestMapRow.Values.Select(x => x.ToString("R", CultureInfo.InvariantCulture))]).Append('\n');
            }

            return stringBuilder.ToString();
        }
    }
}
