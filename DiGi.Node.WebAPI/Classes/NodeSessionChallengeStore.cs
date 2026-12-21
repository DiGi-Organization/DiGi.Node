using DiGi.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Holds the session challenges the server handed out and not yet received back: thirty-two random bytes per challenge, held in memory for <see cref="DiGi.Node.Constants.Duration.SessionChallenge"/> (04 §2.5).
    /// <para>Each call of <see cref="Create"/> makes a new challenge and several may be outstanding, so a stranger who asks for challenges with a known machine id takes nothing from its tray. A challenge is removed at its first use by <see cref="Take"/>, whether the signature that came with it is valid or not, so it can never be tried twice. A restart only makes the tray ask again.</para>
    /// </summary>
    public class NodeSessionChallengeStore
    {
        private readonly ConcurrentDictionary<string, ChallengeEntry> entries_ByChallenge = new(StringComparer.Ordinal);

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeStore"/> class.
        /// </summary>
        /// <param name="timeProvider">The clock the lifetime is measured against; null uses <see cref="TimeProvider.System"/>.</param>
        public NodeSessionChallengeStore(TimeProvider? timeProvider = null)
        {
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Makes a new challenge for a machine and holds it for <see cref="DiGi.Node.Constants.Duration.SessionChallenge"/>.
        /// </summary>
        /// <param name="nodeId">The machine the challenge is for.</param>
        /// <returns>The challenge, unpadded Base64url of 32 random bytes, or null without a machine.</returns>
        public string? Create(Guid nodeId)
        {
            if (nodeId == Guid.Empty)
            {
                return null;
            }

            Prune();

            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            string challenge = System.Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

            entries_ByChallenge[challenge] = new ChallengeEntry(nodeId, timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.SessionChallenge);
            return challenge;
        }

        /// <summary>
        /// Removes the challenge and answers the machine it was made for. A challenge is gone after this call whatever the caller does with the answer (04 §2.5).
        /// </summary>
        /// <param name="challenge">The challenge the request carries.</param>
        /// <returns>The machine the challenge was made for, or null when there is no such live challenge.</returns>
        public Guid? Take(string? challenge)
        {
            if (string.IsNullOrWhiteSpace(challenge))
            {
                return null;
            }

            if (!entries_ByChallenge.TryRemove(challenge, out ChallengeEntry entry))
            {
                return null;
            }

            return entry.ExpiresAt < timeProvider.GetUtcNow() ? null : entry.NodeId;
        }

        private void Prune()
        {
            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            List<string>? expired = null;
            foreach (KeyValuePair<string, ChallengeEntry> pair in entries_ByChallenge)
            {
                if (pair.Value.ExpiresAt < dateTimeOffset)
                {
                    (expired ??= []).Add(pair.Key);
                }
            }

            if (expired is not null)
            {
                foreach (string key in expired)
                {
                    entries_ByChallenge.TryRemove(key, out _);
                }
            }
        }

        private readonly struct ChallengeEntry
        {
            public ChallengeEntry(Guid nodeId, DateTimeOffset expiresAt)
            {
                NodeId = nodeId;
                ExpiresAt = expiresAt;
            }

            public Guid NodeId { get; }

            public DateTimeOffset ExpiresAt { get; }
        }
    }
}
