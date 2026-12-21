using System;
using System.Diagnostics;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The time after a start of the server, or after the service is turned on again, in which a silent machine is not yet taken as gone (16 §7.1).
    /// <para>It is measured on the process's stopwatch, so a change of the machine's clock does not move it.</para>
    /// </summary>
    public class NodeStartupGrace
    {
        private readonly TimeSpan duration;

        private readonly Stopwatch stopwatch = Stopwatch.StartNew();

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStartupGrace"/> class. The grace starts now.
        /// </summary>
        /// <param name="duration">How long it lasts, or null for <see cref="DiGi.Node.Constants.Duration.StartGrace"/>.</param>
        public NodeStartupGrace(TimeSpan? duration = null)
        {
            this.duration = duration ?? DiGi.Node.Constants.Duration.StartGrace;
        }

        /// <summary>
        /// Gets the time at which the grace ends, or null when it has ended.
        /// </summary>
        public DateTimeOffset? EndsAt
        {
            get
            {
                TimeSpan remaining = duration - stopwatch.Elapsed;
                return remaining > TimeSpan.Zero ? DateTimeOffset.UtcNow + remaining : null;
            }
        }

        /// <summary>
        /// Gets the answer whether the grace still runs.
        /// </summary>
        public bool IsActive => stopwatch.Elapsed < duration;

        /// <summary>
        /// Starts the grace again, when the service is turned on again.
        /// </summary>
        public void Restart()
        {
            stopwatch.Restart();
        }
    }
}
