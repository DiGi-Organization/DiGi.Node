namespace DiGi.Node.WebAPI.Constants
{
    /// <summary>
    /// What the steps <c>server.gis.buildingtiles</c> and <c>server.gis.epw</c> may be asked for (11 §2). The defaults are those of the package <c>digi.solar.buildingradiation</c>.
    /// </summary>
    public static class BuildingTiles
    {
        /// <summary>
        /// The most county parts of one step.
        /// </summary>
        public const int CountyParts = 50;

        /// <summary>
        /// The largest neighbour radius in m.
        /// </summary>
        public const int Radius = 500;

        /// <summary>
        /// The most neighbour radii of one step.
        /// </summary>
        public const int Radii = 10;

        /// <summary>
        /// The most faces a building may have to be solved when nothing else is asked for.
        /// </summary>
        public const int DefaultReceiverCount = 400;

        /// <summary>
        /// The edge of a tile in m when nothing else is asked for.
        /// </summary>
        public const int DefaultTileSize = 250;

        /// <summary>
        /// The smallest edge of a tile in m.
        /// </summary>
        public const int MinTileSize = 50;

        /// <summary>
        /// The largest edge of a tile in m.
        /// </summary>
        public const int MaxTileSize = 1000;
    }
}
