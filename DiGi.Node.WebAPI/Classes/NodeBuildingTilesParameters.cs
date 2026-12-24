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
        /// <param name="skipExisting">The answer whether a building with a stored result is left out for that radius.</param>
        /// <param name="buildingCountMax">The most buildings taken of each county part, or null for all.</param>
        /// <param name="tileSize">The edge of a tile in m.</param>
        /// <param name="receiverCountMax">The most faces a building may have to be solved.</param>
        public NodeBuildingTilesParameters(IEnumerable<int> countyIds, IEnumerable<double> radii, bool skipExisting, int? buildingCountMax, int tileSize, int receiverCountMax)
        {
            CountyIds = [.. countyIds];
            Radii = [.. radii];
            SkipExisting = skipExisting;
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
        /// Gets the neighbour radii in m.
        /// </summary>
        public IReadOnlyList<double> Radii { get; }

        /// <summary>
        /// Gets the most faces a building may have to be solved.
        /// </summary>
        public int ReceiverCountMax { get; }

        /// <summary>
        /// Gets the answer whether a building with a stored result is left out for that radius.
        /// </summary>
        public bool SkipExisting { get; }

        /// <summary>
        /// Gets the edge of a tile in m.
        /// </summary>
        public int TileSize { get; }
    }
}
