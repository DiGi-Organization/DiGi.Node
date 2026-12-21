using DiGi.Node.PostgreSQL.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to a change of a setting.
    /// </summary>
    public class NodeSettingChangeResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingChangeResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the change.</param>
        /// <param name="conflictKeys">The two keys of the pair the value would break, or null.</param>
        /// <param name="effectiveAt">The time from which a delayed value counts, or null.</param>
        public NodeSettingChangeResult(NodeSettingChangeOutcome outcome, IEnumerable<string>? conflictKeys = null, DateTimeOffset? effectiveAt = null)
        {
            Outcome = outcome;
            ConflictKeys = conflictKeys is null ? null : [.. conflictKeys];
            EffectiveAt = effectiveAt;
        }

        /// <summary>
        /// Gets what became of the change.
        /// </summary>
        public NodeSettingChangeOutcome Outcome { get; }

        /// <summary>
        /// Gets the two keys of the pair the value would break, the one that must not be above the other first, or null.
        /// </summary>
        public List<string>? ConflictKeys { get; }

        /// <summary>
        /// Gets the time from which a delayed value counts, or null.
        /// </summary>
        public DateTimeOffset? EffectiveAt { get; }
    }
}
