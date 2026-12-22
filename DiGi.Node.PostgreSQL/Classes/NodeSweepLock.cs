using Npgsql;
using System;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The lock of one timer pass: an open transaction that holds the advisory lock. Disposing it ends the transaction, which releases the lock; a lost connection releases it too.
    /// </summary>
    public sealed class NodeSweepLock : IAsyncDisposable
    {
        private readonly NpgsqlConnection npgsqlConnection;
        private readonly NpgsqlTransaction npgsqlTransaction;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSweepLock"/> class.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection that holds the lock.</param>
        /// <param name="npgsqlTransaction">The transaction that holds the lock.</param>
        public NodeSweepLock(NpgsqlConnection npgsqlConnection, NpgsqlTransaction npgsqlTransaction)
        {
            this.npgsqlConnection = npgsqlConnection;
            this.npgsqlTransaction = npgsqlTransaction;
        }

        /// <summary>
        /// Releases the lock and closes its connection.
        /// </summary>
        /// <returns>A task that completes when the lock is released.</returns>
        public async ValueTask DisposeAsync()
        {
            await npgsqlTransaction.DisposeAsync();
            await npgsqlConnection.DisposeAsync();
        }
    }
}
