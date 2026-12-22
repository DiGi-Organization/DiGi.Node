namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The bytes a release key signs for the index of a release: the purpose, a line break and the bytes of the index.
        /// </summary>
        /// <param name="bytes">The exact bytes of the index.</param>
        /// <returns>The bytes to sign, or null when there is nothing to sign.</returns>
        public static byte[]? ReleaseSignatureBytes(byte[]? bytes)
        {
            return PurposeSignatureBytes(Constants.SignaturePurpose.Release, bytes);
        }
    }
}
