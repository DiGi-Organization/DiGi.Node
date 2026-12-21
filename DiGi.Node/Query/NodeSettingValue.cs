using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the stored value of one level of a setting that counts at the time now.
        /// <para>A change can start later: from effectiveAt on (effectiveAt &lt;= now) the value counts, before that the previousValue counts. Null means there is no value at this level, either a reset that has started or nothing before a change.</para>
        /// </summary>
        /// <param name="value">The stored value of the level, or null when there is none.</param>
        /// <param name="previousValue">The stored value of the level before the change, or null when there was none.</param>
        /// <param name="effectiveAt">The time on which the change starts to count.</param>
        /// <param name="now">The time at which the setting is read.</param>
        /// <returns>The value that counts at now, or null when the level has no value at that time.</returns>
        public static long? NodeSettingValue(long? value, long? previousValue, DateTimeOffset effectiveAt, DateTimeOffset now)
        {
            if (effectiveAt <= now)
            {
                return value;
            }

            return previousValue;
        }
    }
}