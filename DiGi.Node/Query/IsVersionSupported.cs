using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether an application version is at least the minimum version. Versions are compared as numbers, and a missing part counts as 0, so "1.0" equals "1.0.0".
        /// </summary>
        /// <param name="version">The version of the application. One that cannot be read is not supported.</param>
        /// <param name="minimumVersion">The minimum version, or null when there is none. One that cannot be read supports nothing.</param>
        /// <returns>True when the version is supported; otherwise, false.</returns>
        public static bool IsVersionSupported(string? version, string? minimumVersion)
        {
            if (!Version.TryParse(version, out Version? version_Actual))
            {
                return false;
            }

            if (minimumVersion is null)
            {
                return true;
            }

            if (!Version.TryParse(minimumVersion, out Version? version_Minimum))
            {
                return false;
            }

            int[] parts_Actual = [version_Actual.Major, version_Actual.Minor, Math.Max(0, version_Actual.Build), Math.Max(0, version_Actual.Revision)];
            int[] parts_Minimum = [version_Minimum.Major, version_Minimum.Minor, Math.Max(0, version_Minimum.Build), Math.Max(0, version_Minimum.Revision)];

            for (int i = 0; i < parts_Actual.Length; i++)
            {
                if (parts_Actual[i] != parts_Minimum[i])
                {
                    return parts_Actual[i] > parts_Minimum[i];
                }
            }

            return true;
        }
    }
}
