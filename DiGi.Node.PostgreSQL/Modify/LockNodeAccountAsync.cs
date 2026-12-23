using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Takes the two locks a change to the limits or the workflows of an account needs, until the transaction ends: the shared lock of the service, so it is not stopped meanwhile, and the lock of the account.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the locks are held; false without a connection.</returns>
        public static async Task<bool> LockNodeAccountAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            await using NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock_shared(hashtext(@service)); SELECT pg_advisory_xact_lock(hashtext(@account), @user_id);", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("service", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);

            return true;
        }
    }
}
