using DiGi.Node.Constants;
using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The text a machine signs to replace its consent: the purpose, the machine, the challenge and the SHA-256 (hexadecimal) of the consent text exactly as sent, one per line.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        /// <param name="challenge">The challenge of the server.</param>
        /// <param name="consent">The consent JSON text as sent.</param>
        /// <returns>The UTF-8 bytes of the text, or null when a part is missing or the challenge holds a line break.</returns>
        public static byte[]? ConsentSignatureBytes(Guid nodeId, string? challenge, string? consent)
        {
            if (nodeId == Guid.Empty || string.IsNullOrWhiteSpace(challenge) || challenge!.IndexOfAny(['\r', '\n']) >= 0 || string.IsNullOrWhiteSpace(consent))
            {
                return null;
            }

            using SHA256 sHA256 = SHA256.Create();
            string hash = BitConverter.ToString(sHA256.ComputeHash(Encoding.UTF8.GetBytes(consent))).Replace("-", string.Empty).ToLowerInvariant();

            return Encoding.UTF8.GetBytes(string.Join("\n", SignaturePurpose.Consent, nodeId.ToString("D"), challenge, hash));
        }
    }
}
