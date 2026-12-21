using DiGi.Node.Classes;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Keeps the settings a route can change or show: those with a level a value may be stored at. The settings at the machine (24 §4) have none, because only the person at the PC changes them.
        /// </summary>
        /// <param name="nodeSettingResults">The settings as they count.</param>
        /// <returns>The settings with a stored level, in their order, or null for no settings.</returns>
        public static List<NodeSettingResult>? NodeSettingResultsSettable(IEnumerable<NodeSettingResult>? nodeSettingResults)
        {
            if (nodeSettingResults is null)
            {
                return null;
            }

            return [.. nodeSettingResults.Where(x => DiGi.Node.Query.NodeSettingDefinition(x.Key)?.NodeSettingSources?.Count > 0)];
        }
    }
}
