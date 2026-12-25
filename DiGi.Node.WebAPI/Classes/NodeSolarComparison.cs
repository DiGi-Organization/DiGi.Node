using DiGi.Node.WebAPI.Enums;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What the comparison of the sample of one machine found. The percentile limits are taken over all values of the sample, so the counts grow over its buildings.
    /// </summary>
    public class NodeSolarComparison
    {
        /// <summary>
        /// Gets how many values of each quantity were compared.
        /// </summary>
        public Dictionary<NodeSolarQuantity, long> Counts { get; } = [];

        /// <summary>
        /// Gets how many values of each quantity were beyond its percentile limit.
        /// </summary>
        public Dictionary<NodeSolarQuantity, long> Counts_Exceeded { get; } = [];

        /// <summary>
        /// Gets how many values were beyond a limit no single value may pass, or could not be compared at all.
        /// </summary>
        public long Count_Refused { get; set; }

        /// <summary>
        /// Gets the first differences found, at most twenty.
        /// </summary>
        public List<NodeSolarDifference> Differences { get; } = [];
    }
}
