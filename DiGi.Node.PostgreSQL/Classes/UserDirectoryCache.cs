using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A user directory that keeps the answers of another one for a short time, so a claim or a session does not read the user database every time (05 §1.2).
    /// <para>Only accounts that were found are kept: a missing or unreadable account is asked again. A deleted account can therefore still pass for up to the kept time.</para>
    /// </summary>
    public class UserDirectoryCache : IUserDirectory
    {
        private readonly IUserDirectory userDirectory;

        private readonly TimeSpan duration;

        private readonly Stopwatch stopwatch = Stopwatch.StartNew();

        private readonly ConcurrentDictionary<int, (NodeUser NodeUser, TimeSpan At)> nodeUsers = new();

        private readonly ConcurrentDictionary<string, (NodeUser NodeUser, TimeSpan At)> nodeUsers_Email = new(StringComparer.Ordinal);

        private readonly ConcurrentDictionary<int, TimeSpan> userIds = new();

        private readonly ConcurrentDictionary<int, (bool IsWriter, TimeSpan At)> writers = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDirectoryCache"/> class.
        /// </summary>
        /// <param name="userDirectory">The directory that is asked.</param>
        /// <param name="duration">How long an answer is kept, or null for five minutes.</param>
        public UserDirectoryCache(IUserDirectory userDirectory, TimeSpan? duration = null)
        {
            this.userDirectory = userDirectory;
            this.duration = duration ?? TimeSpan.FromMinutes(5);
        }

        /// <summary>
        /// Gets the ids of the accounts that exist.
        /// </summary>
        /// <param name="userIds">The ids to check.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The ids that exist, or null when they could not be read.</returns>
        public async Task<List<int>?> ExistingUserIdsAsync(IEnumerable<int>? userIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (userIds is null)
            {
                return null;
            }

            List<int> result = [];
            List<int> userIds_Unknown = [];
            foreach (int userId in userIds.Distinct())
            {
                if (this.userIds.TryGetValue(userId, out TimeSpan at) && stopwatch.Elapsed - at < duration)
                {
                    result.Add(userId);
                }
                else
                {
                    userIds_Unknown.Add(userId);
                }
            }

            if (userIds_Unknown.Count == 0)
            {
                return result;
            }

            List<int>? userIds_Existing = await userDirectory.ExistingUserIdsAsync(userIds_Unknown, commandTimeout, cancellationToken);
            if (userIds_Existing is null)
            {
                return null;
            }

            foreach (int userId in userIds_Existing)
            {
                this.userIds[userId] = stopwatch.Elapsed;
                result.Add(userId);
            }

            return result;
        }

        /// <summary>
        /// Gets the answer whether an account may write shared data.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it may.</returns>
        public async Task<bool> IsSharedDataWriterAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (writers.TryGetValue(userId, out (bool IsWriter, TimeSpan At) entry) && stopwatch.Elapsed - entry.At < duration)
            {
                return entry.IsWriter;
            }

            bool result = await userDirectory.IsSharedDataWriterAsync(userId, commandTimeout, cancellationToken);
            writers[userId] = (result, stopwatch.Elapsed);

            return result;
        }

        /// <summary>
        /// Gets an account by its e-mail address.
        /// </summary>
        /// <param name="email">The e-mail address.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is none; null when the accounts could not be read.</returns>
        public async Task<NodeUserResult?> TryGetUserAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (email is null)
            {
                return new NodeUserResult((NodeUser?)null);
            }

            if (nodeUsers_Email.TryGetValue(email, out (NodeUser NodeUser, TimeSpan At) entry) && stopwatch.Elapsed - entry.At < duration)
            {
                return new NodeUserResult(entry.NodeUser);
            }

            NodeUserResult? result = await userDirectory.TryGetUserAsync(email, commandTimeout, cancellationToken);
            if (result?.NodeUser is NodeUser nodeUser)
            {
                nodeUsers_Email[email] = (nodeUser, stopwatch.Elapsed);
            }

            return result;
        }

        /// <summary>
        /// Gets an account by its id.
        /// </summary>
        /// <param name="userId">The id.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is none; null when the accounts could not be read.</returns>
        public async Task<NodeUserResult?> TryGetUserAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (nodeUsers.TryGetValue(userId, out (NodeUser NodeUser, TimeSpan At) entry) && stopwatch.Elapsed - entry.At < duration)
            {
                return new NodeUserResult(entry.NodeUser);
            }

            NodeUserResult? result = await userDirectory.TryGetUserAsync(userId, commandTimeout, cancellationToken);
            if (result?.NodeUser is NodeUser nodeUser)
            {
                nodeUsers[userId] = (nodeUser, stopwatch.Elapsed);
            }

            return result;
        }
    }
}
