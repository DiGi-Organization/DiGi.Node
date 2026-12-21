using DiGi.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Counts the pairing attempts that are limited in code (04 §8): ten pairing starts per address per hour, one hundred from all addresses together, ten failed approvals of one account per hour followed by a one-hour lockout, five failed lookups or approvals of one pairing code, and one poll of a device code sooner than every five seconds.
    /// <para>The counters live in this process (D8) and age out with their windows, so a restart clears them; that costs nothing because every window is short. A pairing code's counter is keyed on the code as typed and keeps for a day, which is far longer than any code lives.</para>
    /// <para>Which address a request is counted against is decided by <see cref="DiGi.WebAPI.Query.ClientAddress"/> with the options this limiter was created with - one rule shared by every limit that is per address (DiGi-Organization/DiGi.WebAPI#9).</para>
    /// </summary>
    public class NodePairingLimiter
    {
        private static readonly TimeSpan CodeWindow = TimeSpan.FromDays(1);

        private static readonly TimeSpan StartWindow = TimeSpan.FromHours(1);

        private static readonly TimeSpan SweepInterval = TimeSpan.FromMinutes(1);

        private readonly Dictionary<string, Queue<DateTimeOffset>> starts_ByAddress = new(StringComparer.Ordinal);

        private readonly Queue<DateTimeOffset> starts_AllAddresses = new();

        private readonly Dictionary<int, Queue<DateTimeOffset>> failures_ByAccount = [];

        private readonly Dictionary<int, DateTimeOffset> lockouts_ByAccount = [];

        private readonly Dictionary<int, int> attempts_ByAccount = [];

        private readonly Dictionary<string, Queue<DateTimeOffset>> failures_ByCode = new(StringComparer.Ordinal);

        private readonly Dictionary<string, DateTimeOffset> polls_ByCode = new(StringComparer.Ordinal);

        private readonly object sync = new();

        private readonly ClientAddressOptions? clientAddressOptions;

        private readonly TimeProvider timeProvider;

        private DateTimeOffset sweptAt;

        // True while the budget of all addresses is used up and the refusal was not followed by an accepted start. A new process starts
        // with a fresh budget, so what an earlier process told is over: the first accepted start ends it (D92).
        private bool serverLimitActive;

        private bool serverLimitEnded = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingLimiter"/> class.
        /// </summary>
        /// <param name="clientAddressOptions">The proxies and relays whose forwarded headers are accepted when an address is resolved; null trusts nobody.</param>
        /// <param name="timeProvider">The clock the windows are measured against; null uses <see cref="TimeProvider.System"/>.</param>
        public NodePairingLimiter(ClientAddressOptions? clientAddressOptions = null, TimeProvider? timeProvider = null)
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
        /// Counts one pairing start and answers whether it is within both start limits.
        /// </summary>
        /// <param name="address">The address the request came from, as <see cref="ClientAddress"/> answered it.</param>
        /// <param name="serverLimitReached">True when the limit of all addresses together is the one that refused, which calls for an operator alarm (D92).</param>
        /// <returns>True when the pairing may start; false when a limit is reached.</returns>
        public bool TryStartPairing(string? address, out bool serverLimitReached)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                Sweep(dateTimeOffset);

                serverLimitReached = false;

                // The address is asked first and a refused start is counted nowhere, so one address cannot use up
                // the budget of everybody else.
                string key = address ?? string.Empty;
                if (starts_ByAddress.TryGetValue(key, out Queue<DateTimeOffset>? queue_Address))
                {
                    Prune(queue_Address, dateTimeOffset, StartWindow);
                    if (queue_Address.Count >= DiGi.Node.Constants.Limit.PairingStartsPerAddressPerHour)
                    {
                        return false;
                    }
                }

                Prune(starts_AllAddresses, dateTimeOffset, StartWindow);
                if (starts_AllAddresses.Count >= DiGi.Node.Constants.Limit.PairingStartsAllAddressesPerHour)
                {
                    serverLimitReached = true;
                    serverLimitActive = true;
                    serverLimitEnded = false;
                    return false;
                }

                if (serverLimitActive)
                {
                    serverLimitActive = false;
                    serverLimitEnded = true;
                }

                starts_AllAddresses.Enqueue(dateTimeOffset);
                QueueFor(starts_ByAddress, key).Enqueue(dateTimeOffset);
                return true;
            }
        }

        /// <summary>
        /// Says once whether the budget of all addresses together is over, so that the operator alarm of it can end (D92): true after a start was accepted that followed a refusal by this budget, and also for the first start of a new process, which has a fresh budget. A second call answers false until the budget is used up and recovers again.
        /// </summary>
        /// <returns>True when the alarm of the budget should be ended now; false otherwise.</returns>
        public bool TryEndServerLimit()
        {
            lock (sync)
            {
                if (!serverLimitEnded)
                {
                    return false;
                }

                serverLimitEnded = false;
                return true;
            }
        }

        /// <summary>
        /// Answers how long the account may not approve a pairing, or null while it may.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <returns>The time left of the lockout, or null when there is none.</returns>
        public TimeSpan? ApprovalLockout(int userId)
        {
            lock (sync)
            {
                if (!lockouts_ByAccount.TryGetValue(userId, out DateTimeOffset until))
                {
                    return null;
                }

                TimeSpan timeSpan = until - timeProvider.GetUtcNow();
                return timeSpan > TimeSpan.Zero ? timeSpan : null;
            }
        }

        /// <summary>
        /// Takes one of the approval attempts an account has left, in one step, so that approvals sent at the same time cannot all pass before the first failure is counted. Every attempt taken is given back with <see cref="ReleaseApproval"/> once its outcome is recorded.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <returns>Null when the attempt may go on; otherwise how long the account has to wait, and nothing is taken.</returns>
        public TimeSpan? ReserveApproval(int userId)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                Sweep(dateTimeOffset);

                if (lockouts_ByAccount.TryGetValue(userId, out DateTimeOffset until) && until > dateTimeOffset)
                {
                    return until - dateTimeOffset;
                }

                int failures = 0;
                if (failures_ByAccount.TryGetValue(userId, out Queue<DateTimeOffset>? queue))
                {
                    Prune(queue, dateTimeOffset, DiGi.Node.Constants.Duration.PairingApprovalLockout);
                    failures = queue.Count;
                }

                attempts_ByAccount.TryGetValue(userId, out int attempts);
                if (failures + attempts >= DiGi.Node.Constants.Limit.PairingApprovalsPerAccountPerHour)
                {
                    // The attempts in flight may still succeed, so this is a short wait and not a lockout.
                    return TimeSpan.FromSeconds(1);
                }

                attempts_ByAccount[userId] = attempts + 1;
                return null;
            }
        }

        /// <summary>
        /// Gives back an attempt taken with <see cref="ReserveApproval"/>. A failure stays counted through <see cref="RecordApprovalFailure"/>.
        /// </summary>
        /// <param name="userId">The account.</param>
        public void ReleaseApproval(int userId)
        {
            lock (sync)
            {
                if (!attempts_ByAccount.TryGetValue(userId, out int attempts))
                {
                    return;
                }

                if (attempts <= 1)
                {
                    attempts_ByAccount.Remove(userId);
                    return;
                }

                attempts_ByAccount[userId] = attempts - 1;
            }
        }

        /// <summary>
        /// Counts one failed pairing approval of an account. A failure inside a lockout is not counted, so the Security event is raised once at the start of the lockout.
        /// </summary>
        /// <param name="userId">The account that tried to approve.</param>
        /// <returns>True when this failure put the account into a fresh one-hour lockout, which calls for a Security event.</returns>
        public bool RecordApprovalFailure(int userId)
        {
            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                Sweep(dateTimeOffset);

                if (lockouts_ByAccount.TryGetValue(userId, out DateTimeOffset until) && until > dateTimeOffset)
                {
                    return false;
                }

                Queue<DateTimeOffset> queue = QueueFor(failures_ByAccount, userId);
                Prune(queue, dateTimeOffset, DiGi.Node.Constants.Duration.PairingApprovalLockout);
                queue.Enqueue(dateTimeOffset);
                if (queue.Count < DiGi.Node.Constants.Limit.PairingApprovalsPerAccountPerHour)
                {
                    return false;
                }

                queue.Clear();
                lockouts_ByAccount[userId] = dateTimeOffset + DiGi.Node.Constants.Duration.PairingApprovalLockout;
                return true;
            }
        }

        /// <summary>
        /// Answers whether the pairing code had its five failed lookups or approvals and is invalid now.
        /// </summary>
        /// <param name="codeKey">The pairing code as the caller typed it, normalized by the route.</param>
        /// <returns>True when the code is invalid and every further use answers 404.</returns>
        public bool IsCodeInvalid(string? codeKey)
        {
            if (string.IsNullOrWhiteSpace(codeKey))
            {
                return false;
            }

            lock (sync)
            {
                if (!failures_ByCode.TryGetValue(codeKey, out Queue<DateTimeOffset>? queue))
                {
                    return false;
                }

                Prune(queue, timeProvider.GetUtcNow(), CodeWindow);
                return queue.Count >= DiGi.Node.Constants.Limit.PairingCodeFailures;
            }
        }

        /// <summary>
        /// Counts one failed lookup or approval of a pairing code.
        /// </summary>
        /// <param name="codeKey">The pairing code as the caller typed it, normalized by the route.</param>
        /// <returns>True when this failure made the code invalid.</returns>
        public bool RecordCodeFailure(string? codeKey)
        {
            if (string.IsNullOrWhiteSpace(codeKey))
            {
                return false;
            }

            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                Sweep(dateTimeOffset);

                Queue<DateTimeOffset> queue = QueueFor(failures_ByCode, codeKey);
                Prune(queue, dateTimeOffset, CodeWindow);
                if (queue.Count < DiGi.Node.Constants.Limit.PairingCodeFailures)
                {
                    queue.Enqueue(dateTimeOffset);
                }

                return queue.Count >= DiGi.Node.Constants.Limit.PairingCodeFailures;
            }
        }

        /// <summary>
        /// Records one poll of a device code and answers how long the tray must wait before polling again, or null when the poll was in time.
        /// </summary>
        /// <param name="deviceCodeHash">The hash of the device code, the identifier of the pairing.</param>
        /// <returns>The time still to wait, or null when the poll is allowed.</returns>
        public TimeSpan? RecordPoll(string? deviceCodeHash)
        {
            if (string.IsNullOrWhiteSpace(deviceCodeHash))
            {
                return null;
            }

            lock (sync)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                Sweep(dateTimeOffset);

                if (polls_ByCode.TryGetValue(deviceCodeHash, out DateTimeOffset last) && dateTimeOffset - last < DiGi.Node.Constants.Duration.PairingPoll)
                {
                    return DiGi.Node.Constants.Duration.PairingPoll - (dateTimeOffset - last);
                }

                polls_ByCode[deviceCodeHash] = dateTimeOffset;
                return null;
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
            // Run under the lock of the caller. Without it every address, account and code ever seen keeps its entry.
            if (dateTimeOffset - sweptAt < SweepInterval)
            {
                return;
            }

            sweptAt = dateTimeOffset;

            Evict(starts_ByAddress, dateTimeOffset, StartWindow);
            Evict(failures_ByAccount, dateTimeOffset, DiGi.Node.Constants.Duration.PairingApprovalLockout);
            Evict(failures_ByCode, dateTimeOffset, CodeWindow);

            List<int> userIds = [];
            foreach (KeyValuePair<int, DateTimeOffset> pair in lockouts_ByAccount)
            {
                if (pair.Value <= dateTimeOffset)
                {
                    userIds.Add(pair.Key);
                }
            }

            foreach (int userId in userIds)
            {
                lockouts_ByAccount.Remove(userId);
            }

            List<string> deviceCodeHashes = [];
            foreach (KeyValuePair<string, DateTimeOffset> pair in polls_ByCode)
            {
                if (dateTimeOffset - pair.Value >= DiGi.Node.Constants.Duration.PairingPoll)
                {
                    deviceCodeHashes.Add(pair.Key);
                }
            }

            foreach (string deviceCodeHash in deviceCodeHashes)
            {
                polls_ByCode.Remove(deviceCodeHash);
            }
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
