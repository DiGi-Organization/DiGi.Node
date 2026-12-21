using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Makes one machine the default of an account, or takes that back.
        /// <para>The account must hold an active grant on the machine. An account has at most one default machine, so giving one takes the badge from another.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="userId">The account that owns the grant.</param>
        /// <param name="isDefault">True to make the machine the default of the account, false to take it back.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the change was stored, false when the account holds no active grant on the machine, or null without a connection or tables.</returns>
        public static async Task<bool?> SetNodeDefaultAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int userId, bool isDefault, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // Two calls at once would both clear the old badge and then collide on the one-default index.
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            string commandText_Grant = $@"
                SELECT EXISTS (
                    SELECT 1
                    FROM {Constants.TableName.NodeAccess} a
                    JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                    WHERE a.node_id = @node_id AND a.user_id = @user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Grant, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not true)
                {
                    return false;
                }
            }

            if (isDefault)
            {
                // One default machine per account: the old badge goes before the new one is given.
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET is_default = false WHERE user_id = @user_id AND is_default AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET is_default = true WHERE node_id = @node_id AND user_id = @user_id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            else
            {
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET is_default = false WHERE node_id = @node_id AND user_id = @user_id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
