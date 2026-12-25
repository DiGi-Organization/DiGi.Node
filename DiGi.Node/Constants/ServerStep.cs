namespace DiGi.Node.Constants
{
    /// <summary>
    /// The names of the steps that the server itself runs (18 §7). They are part of a server release and no packages.
    /// </summary>
    public static class ServerStep
    {
        /// <summary>
        /// Reads the buildings of county parts with everything that can shade them, one artifact for each tile (18 §7).
        /// </summary>
        public const string GISBuildingTiles = "server.gis.buildingtiles";

        /// <summary>
        /// Reads the weather file of the station that the buildings of county parts belong to (18 §7).
        /// </summary>
        public const string GISEPW = "server.gis.epw";

        /// <summary>
        /// Checks solar results against the server's own solve and writes them to the shared table for an account that may (18 §7, D38).
        /// </summary>
        public const string GISStoreSolarRadiation = "server.gis.storesolarradiation";

        /// <summary>
        /// The comparison of stored results with what they would be calculated from today (25 §4.3). No step of a workflow: it waits in the queue of the server steps.
        /// </summary>
        public const string ResultOverview = "server.results.overview";

        /// <summary>
        /// How the name of every server step begins. No package may use it.
        /// </summary>
        public const string Prefix = "server.";

        /// <summary>
        /// Marks what it is given as the result of the workflow.
        /// </summary>
        public const string Result = "server.result";

        /// <summary>
        /// Turns what a user uploads into an artifact. It is no step of a workflow: a workflow takes the artifact through a parameter.
        /// </summary>
        public const string Upload = "server.upload";
    }
}
