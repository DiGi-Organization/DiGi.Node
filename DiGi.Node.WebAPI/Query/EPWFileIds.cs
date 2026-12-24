using DiGi.GIS.PostgreSQL;
using DiGi.GIS.PostgreSQL.Classes;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the weather stations that the buildings of a county part belong to, each building to the nearest one.
        /// </summary>
        /// <param name="ePWFileLocations">The id and EPSG:2180 location of each station.</param>
        /// <param name="building2DCentroids">The centroids of the buildings.</param>
        /// <returns>The ids of the stations, ascending; empty without a building or a station.</returns>
        public static SortedSet<int> EPWFileIds(this IReadOnlyCollection<(int Id, double X, double Y)> ePWFileLocations, IEnumerable<Building2DCentroid?> building2DCentroids)
        {
            SortedSet<int> result = [];
            foreach (Building2DCentroid? building2DCentroid in building2DCentroids)
            {
                if (building2DCentroid is not null && ePWFileLocations.NearestEPWFileId(building2DCentroid.X, building2DCentroid.Y) is int id)
                {
                    result.Add(id);
                }
            }

            return result;
        }
    }
}
