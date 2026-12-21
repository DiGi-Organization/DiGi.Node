using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The identity of a session token in <c>node.node_session.token_hash</c>: the SHA-256 (hexadecimal) of the token text exactly as it travels. Only this is ever stored; the token itself lives in the tray's memory (04 §2.5).
        /// </summary>
        /// <param name="sessionToken">The session token of a machine.</param>
        /// <returns>The hash, lowercase hexadecimal, or null when the token is missing.</returns>
        public static string? SessionTokenHash(string? sessionToken)
        {
            if (string.IsNullOrWhiteSpace(sessionToken))
            {
                return null;
            }

            return System.Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(sessionToken)));
        }
    }
}
