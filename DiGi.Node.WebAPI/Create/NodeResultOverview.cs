using DiGi.GIS.PostgreSQL.Solar.Enums;
using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Counts the buildings of one county part by their state. A building counts once, by the radius that needs the most.
        /// </summary>
        /// <param name="countyId">The id of the county part.</param>
        /// <param name="states">The states by the reference of the building and the radius.</param>
        /// <param name="computedAt">When the comparison was made.</param>
        /// <param name="isSharedDataWriter">The answer whether results of a run of the caller are stored as shared results.</param>
        /// <returns>The overview, or null without states.</returns>
        public static NodeResultOverview? NodeResultOverview(int countyId, IReadOnlyDictionary<string, Dictionary<double, BuildingSolarRadiationState>>? states, DateTimeOffset computedAt, bool isSharedDataWriter)
        {
            if (states is null)
            {
                return null;
            }

            int upToDateCount = 0;
            int changedCount = 0;
            int missingCount = 0;
            int unknownAgeCount = 0;
            foreach (Dictionary<double, BuildingSolarRadiationState> states_Building in states.Values)
            {
                // The values of the states rise with the need to solve again.
                switch (states_Building.Values.DefaultIfEmpty().Max())
                {
                    case BuildingSolarRadiationState.UpToDate:
                        upToDateCount++;
                        break;

                    case BuildingSolarRadiationState.UnknownAge:
                        unknownAgeCount++;
                        break;

                    case BuildingSolarRadiationState.Changed:
                        changedCount++;
                        break;

                    case BuildingSolarRadiationState.Missing:
                        missingCount++;
                        break;
                }
            }

            return new NodeResultOverview(countyId, upToDateCount, changedCount, missingCount, unknownAgeCount, computedAt, isSharedDataWriter);
        }
    }
}
