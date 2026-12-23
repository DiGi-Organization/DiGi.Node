using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a text is a media type without parameters, such as <c>text/csv</c>. It becomes a header of a download, so nothing else is taken.
        /// </summary>
        /// <param name="mediaType">The text.</param>
        /// <returns>True for a type and a subtype of letters, digits and the signs of RFC 6838, together at most 127 characters; otherwise, false.</returns>
        public static bool IsMediaType(string? mediaType)
        {
            if (mediaType is null || mediaType.Length > 127 || mediaType.Split('/') is not { Length: 2 } parts)
            {
                return false;
            }

            return parts.All(x => x.Length != 0 && x.All(y => y is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9') or '!' or '#' or '$' or '&' or '-' or '^' or '_' or '.' or '+'));
        }
    }
}
