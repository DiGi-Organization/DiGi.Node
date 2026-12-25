using DiGi.GIS.PostgreSQL.Solar.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The comparisons of stored results made for the overview, each kept for <c>Duration.ResultOverviewKept</c> (25 §4.3). They are lost when the host stops, and made again when asked.
    /// <para>A comparison holds shared data every account can read, so one serves every account.</para>
    /// </summary>
    public class NodeResultOverviewCache
    {
        private readonly Dictionary<string, (Dictionary<string, Dictionary<double, BuildingSolarRadiationState>> States, DateTimeOffset ComputedAt)> entries = new(StringComparer.Ordinal);
        private readonly object sync = new();
        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeResultOverviewCache"/> class.
        /// </summary>
        /// <param name="timeProvider">The clock.</param>
        public NodeResultOverviewCache(TimeProvider? timeProvider = null)
        {
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Keeps a comparison, and forgets those kept long enough.
        /// </summary>
        /// <param name="key">What was compared, as <c>Query.NodeResultOverviewKey</c> names it.</param>
        /// <param name="states">The states by the reference of the building and the radius. The cache keeps it; do not change it afterwards.</param>
        public void Set(string key, Dictionary<string, Dictionary<double, BuildingSolarRadiationState>> states)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                foreach (string key_Old in entries.Where(x => dateTimeOffset - x.Value.ComputedAt >= DiGi.Node.Constants.Duration.ResultOverviewKept).Select(x => x.Key).ToList())
                {
                    entries.Remove(key_Old);
                }

                entries[key] = (states, dateTimeOffset);
            }
        }

        /// <summary>
        /// Gets a kept comparison.
        /// </summary>
        /// <param name="key">What was compared.</param>
        /// <param name="states">The states by the reference of the building and the radius; not to be changed.</param>
        /// <param name="computedAt">When the comparison was made.</param>
        /// <returns>True when one is kept that is not too old.</returns>
        public bool TryGet(string key, [NotNullWhen(true)] out Dictionary<string, Dictionary<double, BuildingSolarRadiationState>>? states, out DateTimeOffset computedAt)
        {
            lock (sync)
            {
                if (entries.TryGetValue(key, out (Dictionary<string, Dictionary<double, BuildingSolarRadiationState>> States, DateTimeOffset ComputedAt) entry) && timeProvider.GetUtcNow() - entry.ComputedAt < DiGi.Node.Constants.Duration.ResultOverviewKept)
                {
                    states = entry.States;
                    computedAt = entry.ComputedAt;
                    return true;
                }

                states = null;
                computedAt = default;
                return false;
            }
        }
    }
}
