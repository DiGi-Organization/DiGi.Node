using DiGi.Node.WebAPI.Classes;
using System.Globalization;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets what names the comparison of one county part: the part and every parameter that changes its answer.
        /// </summary>
        /// <param name="nodeBuildingTilesParameters">The parameters of the tile step.</param>
        /// <param name="countyId">The id of the county part.</param>
        /// <returns>The name.</returns>
        public static string NodeResultOverviewKey(this NodeBuildingTilesParameters nodeBuildingTilesParameters, int countyId)
        {
            string radii = string.Join(",", nodeBuildingTilesParameters.Radii.Select(x => x.ToString("R", CultureInfo.InvariantCulture)));
            return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", countyId, radii, nodeBuildingTilesParameters.ReceiverCountMax);
        }
    }
}
