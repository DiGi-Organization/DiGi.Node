using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether the account owned the machine until its removal: the removal and the end of the owner grant are of one transaction, so a grant ended then, or later, was ended by it. A repeat of a removal is answered from this (04 §1).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the removal of the machine ended the owner grant of the account; false for every other account and for a grant ended before; null when it could not be read or without a connection.</returns>
        public static async Task<bool?> IsNodeRemovedFromOwnerAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT EXISTS (
                    SELECT 1
                    FROM {Constants.TableName.NodeAccess} a
                    JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                    WHERE a.node_id = @node_id AND a.user_id = @user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND n.revoked_at IS NOT NULL AND a.revoked_at >= n.revoked_at);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
