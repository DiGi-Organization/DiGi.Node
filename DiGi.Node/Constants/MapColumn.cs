namespace DiGi.Node.Constants
{
    /// <summary>
    /// The columns every map file starts with, before the declared values (25 §5.2).
    /// </summary>
    public static class MapColumn
    {
        /// <summary>
        /// The id of the county part.
        /// </summary>
        public const string CountyId = "countyId";

        /// <summary>
        /// The reference of the building, unique only within its county part.
        /// </summary>
        public const string Reference = "reference";
    }
}
