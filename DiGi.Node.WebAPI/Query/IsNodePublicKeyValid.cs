namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether a public key a request carries is a key this protocol can use: the 91-byte SubjectPublicKeyInfo of an uncompressed P-256 point, Base64 (04 §2.1 rule 5, D43).
        /// </summary>
        /// <param name="publicKey">The public key, Base64 SubjectPublicKeyInfo, or null.</param>
        /// <returns>True when the text is such a key.</returns>
        public static bool IsNodePublicKeyValid(string? publicKey)
        {
            return new DiGi.Node.Classes.PackageKey("node", publicKey).ToSystem_ECParameters() is not null;
        }
    }
}
