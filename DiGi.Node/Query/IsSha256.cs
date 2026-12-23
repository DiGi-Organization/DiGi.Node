using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a text is a SHA-256 as the protocol writes it. The id of an artifact names a file on the server, so nothing else may reach a path.
        /// </summary>
        /// <param name="sha256">The text.</param>
        /// <returns>True for 64 lower-case hexadecimal digits; otherwise, false.</returns>
        public static bool IsSha256(string? sha256)
        {
            return sha256?.Length == 64 && sha256.All(x => x is (>= '0' and <= '9') or (>= 'a' and <= 'f'));
        }
    }
}
