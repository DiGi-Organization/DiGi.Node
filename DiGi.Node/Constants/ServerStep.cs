namespace DiGi.Node.Constants
{
    /// <summary>
    /// The names of the steps that the server itself runs (18 §7). They are part of a server release and no packages.
    /// </summary>
    public static class ServerStep
    {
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
