using DiGi.Node.WebAPI.Classes;
using DiGi.Node.WebAPI.Enums;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether the sample of a machine disagrees with the server: one value beyond a limit no value may pass, or too many values of a quantity beyond its percentile limit (07 §6.2).
        /// </summary>
        /// <param name="nodeSolarComparison">What the comparison found.</param>
        /// <param name="nodeSolarTolerances">The limits.</param>
        /// <returns>True when nothing of the batch may be written.</returns>
        public static bool IsNodeSolarDisagreement(this NodeSolarComparison nodeSolarComparison, NodeSolarTolerances nodeSolarTolerances)
        {
            if (nodeSolarComparison.Count_Refused > 0)
            {
                return true;
            }

            foreach (KeyValuePair<NodeSolarQuantity, long> keyValuePair in nodeSolarComparison.Counts_Exceeded)
            {
                long count = nodeSolarComparison.Counts.TryGetValue(keyValuePair.Key, out long value) ? value : 0;
                if (keyValuePair.Value > count * (1 - nodeSolarTolerances.Percentile))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
