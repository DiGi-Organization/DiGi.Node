using DiGi.GIS.PostgreSQL.Solar.Enums;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What the steps <c>server.gis.buildingtiles</c> and <c>server.gis.epw</c> were asked for, checked by <c>Create.NodeBuildingTilesParameters</c>.
    /// </summary>
    public class NodeBuildingTilesParameters
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBuildingTilesParameters"/> class.
        /// </summary>
        /// <param name="countyIds">The ids of the county parts, never their codes.</param>
        /// <param name="radii">The neighbour radii in m, each once and ascending.</param>
        /// <param name="selection">Which buildings are taken, for each radius.</param>
        /// <param name="includeUnknownAge">The answer whether, with only the missing and changed ones, results whose age cannot be told are taken too.</param>
        /// <param name="buildingCountMax">The most buildings taken of each county part, or null for all.</param>
        /// <param name="tileSize">The edge of a tile in m.</param>
        /// <param name="receiverCountMax">The most faces a building may have to be solved.</param>
        public NodeBuildingTilesParameters(IEnumerable<int> countyIds, IEnumerable<double> radii, BuildingSelection selection, bool includeUnknownAge, int? buildingCountMax, int tileSize, int receiverCountMax)
        {
            CountyIds = [.. countyIds];
            Radii = [.. radii];
            Selection = selection;
            IncludeUnknownAge = includeUnknownAge;
            BuildingCountMax = buildingCountMax;
            TileSize = tileSize;
            ReceiverCountMax = receiverCountMax;
        }

        /// <summary>
        /// Gets the most buildings taken of each county part, or null for all.
        /// </summary>
        public int? BuildingCountMax { get; }

        /// <summary>
        /// Gets the ids of the county parts.
        /// </summary>
        public IReadOnlyList<int> CountyIds { get; }

        /// <summary>
        /// Gets the answer whether, with only the missing and changed ones, results whose age cannot be told are taken too.
        /// </summary>
        public bool IncludeUnknownAge { get; }

        /// <summary>
        /// Gets the neighbour radii in m.
        /// </summary>
        public IReadOnlyList<double> Radii { get; }

        /// <summary>
        /// Gets the most faces a building may have to be solved.
        /// </summary>
        public int ReceiverCountMax { get; }

        /// <summary>
        /// Gets which buildings are taken, for each radius.
        /// </summary>
        public BuildingSelection Selection { get; }

        /// <summary>
        /// Gets the edge of a tile in m.
        /// </summary>
        public int TileSize { get; }
    }
}
