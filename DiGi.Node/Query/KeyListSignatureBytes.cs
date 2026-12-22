namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The bytes a release key signs for the list of server keys: the purpose, a line break and the bytes of the list.
        /// </summary>
        /// <param name="bytes">The exact bytes of the list.</param>
        /// <returns>The bytes to sign, or null when there is nothing to sign.</returns>
        public static byte[]? KeyListSignatureBytes(byte[]? bytes)
        {
            return PurposeSignatureBytes(Constants.SignaturePurpose.KeyList, bytes);
        }
    }
}
