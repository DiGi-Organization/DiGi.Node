namespace DiGi.Node.WebAPI.Constants
{
    /// <summary>
    /// The fixed values of the DiGi Node web API.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The number of seconds a caller is asked to wait after a 503.
        /// </summary>
        public const int RetryAfterSeconds = 30;

        /// <summary>
        /// The highest <c>runtimeApi</c> a package published through the operator route may state: the highest version of the runtime surface the workers support. It rises together with <c>DiGi.Node.Runtime</c>.
        /// </summary>
        public const int RuntimeApiMaximum = 1;

        /// <summary>
        /// The most bytes of <c>manifest.json</c> the operator route reads out of a package before it checks its signature.
        /// </summary>
        public const int ManifestMaximumBytes = 1024 * 1024;

        /// <summary>
        /// The most characters of the reason of an operator action.
        /// </summary>
        public const int ReasonMaximumLength = 500;
    }
}
