using DiGi.Node.Constants;
using System;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The text both the old and the new key sign to rotate the key: the purpose, the machine, the challenge and the new public key, one per line.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        /// <param name="challenge">The challenge of the server.</param>
        /// <param name="newPublicKey">The new public key, Base64 SubjectPublicKeyInfo.</param>
        /// <returns>The UTF-8 bytes of the text, or null when a part is missing or holds a line break.</returns>
        public static byte[]? KeyRotationSignatureBytes(Guid nodeId, string? challenge, string? newPublicKey)
        {
            if (nodeId == Guid.Empty || string.IsNullOrWhiteSpace(challenge) || challenge!.IndexOfAny(['\r', '\n']) >= 0 || string.IsNullOrWhiteSpace(newPublicKey) || newPublicKey!.IndexOfAny(['\r', '\n']) >= 0)
            {
                return null;
            }

            return Encoding.UTF8.GetBytes(string.Join("\n", SignaturePurpose.KeyRotation, nodeId.ToString("D"), challenge, newPublicKey));
        }
    }
}
