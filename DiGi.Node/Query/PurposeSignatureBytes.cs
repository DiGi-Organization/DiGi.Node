using System;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The bytes to sign for a document with a purpose: the purpose, a line break and the bytes of the document. A manifest is signed without a purpose and starts with a brace, so neither can pass for the other.
        /// </summary>
        /// <param name="purpose">The purpose, one of <see cref="Constants.SignaturePurpose"/>.</param>
        /// <param name="bytes">The exact bytes of the document.</param>
        /// <returns>The bytes to sign, or null when the purpose is missing or holds a line break, or there is no document.</returns>
        public static byte[]? PurposeSignatureBytes(string? purpose, byte[]? bytes)
        {
            if (string.IsNullOrWhiteSpace(purpose) || purpose!.IndexOfAny(['\r', '\n']) >= 0 || bytes is null || bytes.Length == 0)
            {
                return null;
            }

            byte[] bytes_Purpose = Encoding.UTF8.GetBytes(purpose + "\n");
            byte[] result = new byte[bytes_Purpose.Length + bytes.Length];
            Buffer.BlockCopy(bytes_Purpose, 0, result, 0, bytes_Purpose.Length);
            Buffer.BlockCopy(bytes, 0, result, bytes_Purpose.Length, bytes.Length);

            return result;
        }
    }
}
