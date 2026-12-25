using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Counts the estimates each account asked for in the last hour (<c>estimates.maxPerHour</c>, 24 §2). Register as a singleton.
    /// <para>The counters live in this process (D8) and age out with their window, so a restart clears them; that costs nothing because the window is short.</para>
    /// </summary>
    public class NodeEstimateLimiter
    {
        private static readonly TimeSpan Window = TimeSpan.FromHours(1);

        private readonly Dictionary<int, Queue<DateTimeOffset>> estimates_ByAccount = [];

        private readonly object sync = new();

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEstimateLimiter"/> class.
        /// </summary>
        /// <param name="timeProvider">The clock the window is measured against; null uses <see cref="TimeProvider.System"/>.</param>
        public NodeEstimateLimiter(TimeProvider? timeProvider = null)
        {
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Counts one estimate and answers whether the account is within its limit.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="maxPerHour">The limit of the account.</param>
        /// <returns>True when the estimate may be made; a refused one is not counted.</returns>
        public bool TryEstimate(int userId, long maxPerHour)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                if (!estimates_ByAccount.TryGetValue(userId, out Queue<DateTimeOffset>? queue))
                {
                    queue = new();
                    estimates_ByAccount[userId] = queue;
                }

                while (queue.Count != 0 && dateTimeOffset - queue.Peek() >= Window)
                {
                    queue.Dequeue();
                }

                if (queue.Count >= maxPerHour)
                {
                    return false;
                }

                queue.Enqueue(dateTimeOffset);
                return true;
            }
        }
    }
}
