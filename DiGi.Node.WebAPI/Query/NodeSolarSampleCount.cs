using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how many buildings of a machine the server solves again (07 §6, D38): the share of <c>results.spotCheckPercent</c>, at least <c>results.spotCheckMinimum</c>, and all of them when there are fewer.
        /// </summary>
        /// <param name="buildingCount">The number of buildings of the machine in the batch.</param>
        /// <param name="nodeSettingResults">The settings that count; one that is missing, or null when they could not be read, gives its default: 2 % and 5 buildings, which are also the least the operator can set.</param>
        /// <returns>The size of the sample.</returns>
        public static int NodeSolarSampleCount(int buildingCount, IEnumerable<NodeSettingResult>? nodeSettingResults = null)
        {
            long percent = nodeSettingResults?.FirstOrDefault(x => x.Key == "results.spotCheckPercent")?.Value ?? 2;
            long minimum = nodeSettingResults?.FirstOrDefault(x => x.Key == "results.spotCheckMinimum")?.Value ?? 5;

            return (int)Math.Max(0, Math.Min(buildingCount, Math.Max(minimum, ((buildingCount * percent) + 99) / 100)));
        }
    }
}
