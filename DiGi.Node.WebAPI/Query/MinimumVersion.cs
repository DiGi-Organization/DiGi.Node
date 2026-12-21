using DiGi.Node.WebAPI.Classes;
using System;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the minimum tray version that applies now (D91, 09 §5.1): the current one, or the announced one once its date has come - whichever is the higher.
        /// <para>An announcement left over from an earlier release therefore never lowers a minimum that was raised afterwards.</para>
        /// </summary>
        /// <param name="nodeConfiguration">The settings of the running service; null means there is no minimum.</param>
        /// <param name="now">The time to judge the announced date against.</param>
        /// <returns>The minimum version, or null when none applies.</returns>
        public static string? MinimumVersion(this NodeConfiguration? nodeConfiguration, DateTimeOffset now)
        {
            if (nodeConfiguration is null)
            {
                return null;
            }

            string? minimumVersion = nodeConfiguration.MinimumVersion;

            if (nodeConfiguration.NextMinimumVersion is not string nextMinimumVersion || nodeConfiguration.NextMinimumVersionAt is not DateTimeOffset nextMinimumVersionAt || nextMinimumVersionAt > now)
            {
                return minimumVersion;
            }

            return minimumVersion is null || DiGi.Node.Query.IsVersionSupported(nextMinimumVersion, minimumVersion) ? nextMinimumVersion : minimumVersion;
        }
    }
}
