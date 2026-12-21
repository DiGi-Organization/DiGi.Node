using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The identity of a public key in <c>node.node_session.key_public_hash</c>: the SHA-256 (hexadecimal) of the key text exactly as it is stored, Base64 SubjectPublicKeyInfo.
        /// <para>Hashing the stored text, not the decoded key, keeps the value reproducible from the database row alone.</para>
        /// </summary>
        /// <param name="publicKey">The public key of a machine, Base64 SubjectPublicKeyInfo.</param>
        /// <returns>The hash, lowercase hexadecimal, or null when the key is missing.</returns>
        public static string? KeyPublicHash(string? publicKey)
        {
            if (string.IsNullOrWhiteSpace(publicKey))
            {
                return null;
            }

            using SHA256 sHA256 = SHA256.Create();
            return BitConverter.ToString(sHA256.ComputeHash(Encoding.UTF8.GetBytes(publicKey))).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}
