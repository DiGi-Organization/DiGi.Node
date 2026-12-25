using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Picks the elements of a trial run by their number of units: the smallest, the largest and evenly between them, so three are one small, one middle and one large (25 §3.3).
        /// <para>The choice depends only on the units and their order, so a second trial of the same run takes the same elements.</para>
        /// </summary>
        /// <param name="unitCounts">The units of each element, in the order of the elements.</param>
        /// <param name="count">How many to pick; one takes the middle one.</param>
        /// <returns>The indexes of the picked elements, ascending; all of them when there are no more than asked for.</returns>
        public static List<int> NodeTrialElements(this IReadOnlyList<long>? unitCounts, int count)
        {
            if (unitCounts is null || count <= 0)
            {
                return [];
            }

            List<int> indexes = [.. Enumerable.Range(0, unitCounts.Count)];
            if (unitCounts.Count <= count)
            {
                return indexes;
            }

            List<int> indexes_Ranked = [.. indexes.OrderBy(x => unitCounts[x]).ThenBy(x => x)];
            if (count == 1)
            {
                return [indexes_Ranked[indexes_Ranked.Count / 2]];
            }

            List<int> result = [];
            for (int i = 0; i < count; i++)
            {
                result.Add(indexes_Ranked[(int)Math.Round(i * (indexes_Ranked.Count - 1) / (double)(count - 1), MidpointRounding.AwayFromZero)]);
            }

            result.Sort();
            return result;
        }
    }
}
