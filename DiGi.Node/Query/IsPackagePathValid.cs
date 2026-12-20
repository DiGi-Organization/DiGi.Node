using System;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the path of a package file is safe to extract on Windows: relative, with forward slashes, inside one of the package folders, and without a segment Windows would read as something else.
        /// </summary>
        /// <param name="path">The path from the manifest.</param>
        /// <returns>True when the path is safe; otherwise, false.</returns>
        public static bool IsPackagePathValid(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string[] segments = path!.Split('/');
            if (segments.Length < 2 || segments[0] is not (Constants.DirectoryName.Lib or Constants.DirectoryName.Runtimes or Constants.DirectoryName.Tool))
            {
                return false;
            }

            string[] deviceNames = ["con", "prn", "aux", "nul", "conin$", "conout$"];
            foreach (string segment in segments)
            {
                // An empty segment, "." and ".." all end here too: the last character may not be a dot.
                if (segment.Length == 0 || segment[segment.Length - 1] is '.' or ' ')
                {
                    return false;
                }

                if (segment.Any(x => char.IsControl(x) || x is '\\' or ':' or '*' or '?' or '"' or '<' or '>' or '|'))
                {
                    return false;
                }

                // Windows ignores an extension behind a device name, and spaces before it: "nul .txt" is still the device.
                string name = segment.Split('.')[0].TrimEnd(' ');
                if (deviceNames.Contains(name, StringComparer.OrdinalIgnoreCase))
                {
                    return false;
                }

                // com0-com9 and lpt0-lpt9, and the superscript digits Windows treats the same way.
                if (name.Length == 4 && (name.StartsWith("com", StringComparison.OrdinalIgnoreCase) || name.StartsWith("lpt", StringComparison.OrdinalIgnoreCase)) && name[3] is (>= '0' and <= '9') or '\u00B9' or '\u00B2' or '\u00B3')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
