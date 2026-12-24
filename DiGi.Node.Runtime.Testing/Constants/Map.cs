namespace DiGi.Node.Runtime.Testing.Constants
{
    /// <summary>
    /// The rules of the <c>map</c> output of a step.
    /// </summary>
    public static class Map
    {
        /// <summary>
        /// The first column, the id of the county part.
        /// </summary>
        public const string CountyId = "countyId";

        /// <summary>
        /// The second column, the reference of the building, unique only within its county part.
        /// </summary>
        public const string Reference = "reference";

        /// <summary>
        /// The most value columns.
        /// </summary>
        public const int Values = 10;
    }
}
