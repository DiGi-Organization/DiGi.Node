namespace DiGi.Node.Constants
{
    /// <summary>
    /// The fixed addresses and formats of DiGi Node.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The base address of the web API of DiGi Node.
        /// </summary>
        public const string NodeWebAPIUri = "https://api.digiproject.uk";

        /// <summary>
        /// The characters of a user code: no zero, one, letter O, letter I or letter L.
        /// </summary>
        public const string UserCodeAlphabet = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";

        /// <summary>
        /// The number of characters of a user code, shown in two groups of four.
        /// </summary>
        public const int UserCodeLength = 8;
    }
}
