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

        /// <summary>
        /// The page where the user approves a pairing. The tray opens it with <c>?code=</c> and the user code. The page itself comes with DiGi-Organization/DiGi.User.WebAPI.UI#4; until then this is the site it will live on.
        /// </summary>
        public const string PairingVerificationUri = "https://gis.digiproject.uk";
    }
}
