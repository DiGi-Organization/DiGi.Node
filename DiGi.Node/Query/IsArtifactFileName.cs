using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a text may be the file name of an artifact (18 §4.1). The name is a label and never a path, but it must be harmless where somebody uses it as one.
        /// </summary>
        /// <param name="fileName">The file name.</param>
        /// <returns>True for 1 to 255 characters without a slash, backslash, colon, control character or dot or space at the end, that are no device of Windows; otherwise, false.</returns>
        public static bool IsArtifactFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || fileName!.Length > Constants.Limit.ArtifactFileNameLength || fileName[fileName.Length - 1] is '.' or ' ')
            {
                return false;
            }

            return !fileName.Any(x => char.IsControl(x) || x is '/' or '\\' or ':') && !IsWindowsDeviceName(fileName);
        }
    }
}
