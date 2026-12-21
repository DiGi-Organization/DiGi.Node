using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The settings for everybody, kept in memory (24 §6): read again at once after a change through a route and otherwise every <see cref="DiGi.Node.Constants.Duration.SettingRenewal"/>, so a change needs no restart.
    /// <para>Only what counts for everybody is kept; the values of one account are read from the database where they are needed. A value that cannot be read is never kept and never replaced by the default: the caller gets null and refuses with 503 (24 §7 rule 9).</para>
    /// </summary>
    public class NodeSettingCache : IDisposable
    {
        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);
        private readonly TimeProvider timeProvider;

        private List<NodeSettingResult>? nodeSettingResults;
        private DateTimeOffset readAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingCache"/> class.
        /// </summary>
        /// <param name="timeProvider">The clock.</param>
        public NodeSettingCache(TimeProvider? timeProvider = null)
        {
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Gets the settings as they count for everybody, from memory while they are not older than the renewal time.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database to read from when the values are older.</param>
        /// <param name="cancellationToken">The token that cancels the read.</param>
        /// <returns>The settings, or null when they could not be read.</returns>
        public async Task<List<NodeSettingResult>?> NodeSettingResultsAsync(NodePostgreSQLConverter? nodePostgreSQLConverter, CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken);
            try
            {
                if (nodeSettingResults is not null && timeProvider.GetUtcNow() - readAt < DiGi.Node.Constants.Duration.SettingRenewal)
                {
                    return [.. nodeSettingResults];
                }

                return await ReadAsync(nodePostgreSQLConverter, cancellationToken);
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// Reads the settings for everybody again now. A route calls it after a change, so the new value counts at once.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database to read from.</param>
        /// <param name="cancellationToken">The token that cancels the read.</param>
        /// <returns>The settings, or null when they could not be read.</returns>
        public async Task<List<NodeSettingResult>?> RenewAsync(NodePostgreSQLConverter? nodePostgreSQLConverter, CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken);
            try
            {
                return await ReadAsync(nodePostgreSQLConverter, cancellationToken);
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// Releases the lock of the cache.
        /// </summary>
        public void Dispose()
        {
            semaphoreSlim.Dispose();
            GC.SuppressFinalize(this);
        }

        private async Task<List<NodeSettingResult>?> ReadAsync(NodePostgreSQLConverter? nodePostgreSQLConverter, CancellationToken cancellationToken)
        {
            List<NodeSettingResult>? nodeSettingResults_Read = nodePostgreSQLConverter is null ? null : await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            if (nodeSettingResults_Read is null)
            {
                nodeSettingResults = null;
                return null;
            }

            nodeSettingResults = nodeSettingResults_Read;
            readAt = timeProvider.GetUtcNow();
            return [.. nodeSettingResults_Read];
        }
    }
}
