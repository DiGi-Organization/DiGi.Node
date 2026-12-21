using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The identity of a job or delivery token in <c>node.job</c>: the SHA-256 (hexadecimal) of the token text exactly as it travels (04 §4.2). Only this is ever stored.
        /// </summary>
        /// <param name="jobToken">The job or delivery token.</param>
        /// <returns>The hash, lowercase hexadecimal, or null when the token is missing.</returns>
        public static string? JobTokenHash(string? jobToken)
        {
            if (string.IsNullOrWhiteSpace(jobToken))
            {
                return null;
            }

            return System.Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(jobToken)));
        }
    }
}
