using DiGi.Node.Constants;
using System;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The text a machine signs to ask for a session: the purpose, the machine and the challenge, one per line.
        /// </summary>
        /// <param name="nodeId">The id of the machine.</param>
        /// <param name="challenge">The challenge of the server.</param>
        /// <returns>The UTF-8 bytes of the text, or null when a part is missing or holds a line break.</returns>
        public static byte[]? SessionSignatureBytes(Guid nodeId, string? challenge)
        {
            if (nodeId == Guid.Empty || string.IsNullOrWhiteSpace(challenge) || challenge!.IndexOfAny(['\r', '\n']) >= 0)
            {
                return null;
            }

            return Encoding.UTF8.GetBytes(string.Join("\n", SignaturePurpose.Session, nodeId.ToString("D"), challenge));
        }
    }
}
