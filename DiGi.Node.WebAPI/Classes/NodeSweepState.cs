using System;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// When the timer of the sweeps and timely events last ran. It lives in memory (D8, one host process), so that a request can tell that the timer stands.
    /// </summary>
    public class NodeSweepState
    {
        private readonly object @lock = new();

        private DateTimeOffset? lastCompletedAt;
        private DateTimeOffset? lastDailyAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSweepState"/> class. The timer starts now.
        /// </summary>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        public NodeSweepState(TimeProvider? timeProvider = null)
        {
            StartedAt = (timeProvider ?? TimeProvider.System).GetUtcNow();
        }

        /// <summary>
        /// Gets the time the state was created, counted as the start of the timer.
        /// </summary>
        public DateTimeOffset StartedAt { get; }

        /// <summary>
        /// Gets or sets the time the last pass finished, or null when none did.
        /// </summary>
        public DateTimeOffset? LastCompletedAt
        {
            get
            {
                lock (@lock)
                {
                    return lastCompletedAt;
                }
            }

            set
            {
                lock (@lock)
                {
                    lastCompletedAt = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the time the daily work last finished, or null when it did not yet.
        /// </summary>
        public DateTimeOffset? LastDailyAt
        {
            get
            {
                lock (@lock)
                {
                    return lastDailyAt;
                }
            }

            set
            {
                lock (@lock)
                {
                    lastDailyAt = value;
                }
            }
        }
    }
}
