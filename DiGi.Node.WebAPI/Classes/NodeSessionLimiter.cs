using DiGi.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Counts the session attempts that are limited in code (04 §2.5, 04 §8): thirty challenges per address per minute, ten sessions of one machine per minute and sixty per hour, and the failed signatures of one machine whose owners are told after ten within an hour.
    /// <para>The counters live in this process (D8) and age out with their windows, so a restart clears them. Only a session that is actually created counts against the session limits: a failed signature never locks the machine, because that would let a stranger lock its owner out of it (04 §2.5).</para>
    /// <para>Which address a request is counted against is decided by <see cref="DiGi.WebAPI.Query.ClientAddress"/> with the options this limiter was created with (DiGi-Organization/DiGi.WebAPI#9).</para>
    /// </summary>
    public class NodeSessionLimiter
    {
        private readonly Dictionary<string, Queue<DateTimeOffset>> challenges_ByAddress = new(StringComparer.Ordinal);

        private readonly Dictionary<Guid, Queue<DateTimeOffset>> sessions_PerMinute = [];

        private readonly Dictionary<Guid, Queue<DateTimeOffset>> sessions_PerHour = [];

        private readonly Dictionary<Guid, Queue<DateTimeOffset>> failures_ByNode = [];

        private readonly object sync = new();

        private readonly ClientAddressOptions? clientAddressOptions;

        private readonly TimeProvider timeProvider;

        private DateTimeOffset sweptAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionLimiter"/> class.
        /// </summary>
        /// <param name="clientAddressOptions">The proxies and relays whose forwarded headers are accepted when an address is resolved; null trusts nobody.</param>
        /// <param name="timeProvider">The clock the windows are measured against; null uses <see cref="TimeProvider.System"/>.</param>
        public NodeSessionLimiter(ClientAddressOptions? clientAddressOptions = null, TimeProvider? timeProvider = null)
        {
            this.clientAddressOptions = clientAddressOptions;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// The address a request is counted against, the shared rule of <see cref="DiGi.WebAPI.Query.ClientAddress"/>.
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <returns>The address to count against, or null when the request names none.</returns>
        public string? ClientAddress(HttpContext? httpContext)
        {
            return DiGi.WebAPI.Query.ClientAddress(httpContext, clientAddressOptions);
        }

        /// <summary>
        /// Counts one challenge request and answers how long the address must wait when its minute is full.
        /// </summary>
        /// <param name="address">The address the request came from, as <see cref="ClientAddress"/> answered it.</param>
        /// <returns>Null when the challenge may be issued; otherwise the time left of the minute, for the <c>Retry-After</c> header of the 429.</returns>
        public TimeSpan? RecordChallenge(string? address)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();

                Sweep(dateTimeOffset);

                Queue<DateTimeOffset> queue = QueueFor(challenges_ByAddress, address ?? string.Empty);
                Prune(queue, dateTimeOffset, TimeSpan.FromMinutes(1));
                if (queue.Count >= DiGi.Node.Constants.Limit.SessionChallengesPerAddressPerMinute)
                {
                    // A refused request is not counted, so a flood does not grow the queue.
                    return TimeSpan.FromMinutes(1) - (dateTimeOffset - queue.Peek());
                }

                queue.Enqueue(dateTimeOffset);
                return null;
            }
        }

        /// <summary>
        /// Counts one created session of a machine and answers how long the machine must wait when its minute or its hour is full.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <returns>Null when the session may be created; otherwise the time left of the window, for the <c>Retry-After</c> header of the 429.</returns>
        public TimeSpan? RecordSession(Guid nodeId)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                Sweep(dateTimeOffset);

                Queue<DateTimeOffset> queue_Hour = QueueFor(sessions_PerHour, nodeId);
                Prune(queue_Hour, dateTimeOffset, TimeSpan.FromHours(1));
                if (queue_Hour.Count >= DiGi.Node.Constants.Limit.SessionTokensPerNodePerHour)
                {
                    return TimeSpan.FromHours(1) - (dateTimeOffset - queue_Hour.Peek());
                }

                Queue<DateTimeOffset> queue_Minute = QueueFor(sessions_PerMinute, nodeId);
                Prune(queue_Minute, dateTimeOffset, TimeSpan.FromMinutes(1));
                if (queue_Minute.Count >= DiGi.Node.Constants.Limit.SessionTokensPerNodePerMinute)
                {
                    return TimeSpan.FromMinutes(1) - (dateTimeOffset - queue_Minute.Peek());
                }

                queue_Hour.Enqueue(dateTimeOffset);
                queue_Minute.Enqueue(dateTimeOffset);
                return null;
            }
        }

        /// <summary>
        /// Counts one failed signature of a machine and answers whether its owners are to be told. The machine itself is never locked out.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <returns>True when this failure crossed the threshold and a <see cref="DiGi.Node.Enums.NodeEventType.NodeSessionFailures"/> event should be written.</returns>
        public bool RecordSignatureFailure(Guid nodeId)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();

                Sweep(dateTimeOffset);

                Queue<DateTimeOffset> queue = QueueFor(failures_ByNode, nodeId);
                Prune(queue, dateTimeOffset, DiGi.Node.Constants.Duration.SessionFailureWindow);
                queue.Enqueue(dateTimeOffset);

                // One more than the threshold is enough to know that it was passed; anything older is dropped.
                while (queue.Count > DiGi.Node.Constants.Limit.SessionSignatureFailuresBeforeEvent + 1)
                {
                    queue.Dequeue();
                }

                return queue.Count == DiGi.Node.Constants.Limit.SessionSignatureFailuresBeforeEvent;
            }
        }

        private static Queue<DateTimeOffset> QueueFor<T>(Dictionary<T, Queue<DateTimeOffset>> dictionary, T key)
            where T : notnull
        {
            if (!dictionary.TryGetValue(key, out Queue<DateTimeOffset>? queue))
            {
                queue = new Queue<DateTimeOffset>();
                dictionary[key] = queue;
            }

            return queue;
        }

        private static void Evict<T>(Dictionary<T, Queue<DateTimeOffset>> dictionary, DateTimeOffset dateTimeOffset, TimeSpan window)
            where T : notnull
        {
            List<T> keys = [];
            foreach (KeyValuePair<T, Queue<DateTimeOffset>> pair in dictionary)
            {
                Prune(pair.Value, dateTimeOffset, window);
                if (pair.Value.Count == 0)
                {
                    keys.Add(pair.Key);
                }
            }

            foreach (T key in keys)
            {
                dictionary.Remove(key);
            }
        }

        private void Sweep(DateTimeOffset dateTimeOffset)
        {
            // Run under the lock of the caller. Without it every address and machine ever seen keeps its entry.
            if (dateTimeOffset - sweptAt < TimeSpan.FromMinutes(1))
            {
                return;
            }

            sweptAt = dateTimeOffset;

            Evict(challenges_ByAddress, dateTimeOffset, TimeSpan.FromMinutes(1));
            Evict(sessions_PerMinute, dateTimeOffset, TimeSpan.FromMinutes(1));
            Evict(sessions_PerHour, dateTimeOffset, TimeSpan.FromHours(1));
            Evict(failures_ByNode, dateTimeOffset, DiGi.Node.Constants.Duration.SessionFailureWindow);
        }

        private static void Prune(Queue<DateTimeOffset> queue, DateTimeOffset dateTimeOffset, TimeSpan window)
        {
            DateTimeOffset dateTimeOffset_Oldest = dateTimeOffset - window;
            while (queue.Count > 0 && queue.Peek() <= dateTimeOffset_Oldest)
            {
                queue.Dequeue();
            }
        }
    }
}
