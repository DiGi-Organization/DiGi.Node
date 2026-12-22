using System;
using System.Text.RegularExpressions;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a name is one of the files of a release that everybody may download: the signed index, the installer, or a full or delta package of the channel <c>stable</c>. Anything else is refused, so neither a path nor another file of the folder can be asked for.
        /// </summary>
        /// <param name="fileName">The name, compared with its case.</param>
        /// <returns>True for a file of a release; otherwise, false.</returns>
        public static bool IsReleaseFileName(string? fileName)
        {
            if (fileName is null || fileName.Length > 100)
            {
                return false;
            }

            return string.Equals(fileName, Constants.ReleaseFileName.Index, StringComparison.Ordinal)
                || string.Equals(fileName, Constants.ReleaseFileName.Setup, StringComparison.Ordinal)
                || Regex.IsMatch(fileName, @"\ADiGi\.Node-[0-9]+\.[0-9]+\.[0-9]+-stable-(full|delta)\.nupkg\z", RegexOptions.CultureInvariant);
        }
    }
}
