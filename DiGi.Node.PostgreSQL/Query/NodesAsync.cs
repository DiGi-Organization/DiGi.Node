using Npgsql;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the machines an account may use, that is the nodes whose access grant for the account is accepted and not revoked.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account whose usable machines are asked for.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The usable machines ordered by creation and identifier, an empty list when there is none or the table is missing, or null without a connection.</returns>
        public static async Task<List<DiGi.Node.Classes.Node>?> NodesAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            List<DiGi.Node.Classes.Node> nodes = [];

            await using NpgsqlCommand npgsqlCommand = new($"SELECT n.* FROM {Constants.TableName.Node} n JOIN {Constants.TableName.NodeAccess} a ON a.node_id = n.id WHERE a.user_id = @user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL ORDER BY n.created_at, n.id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            NpgsqlParameter npgsqlParameter = npgsqlCommand.Parameters.Add("@user_id", NpgsqlTypes.NpgsqlDbType.Integer);
            npgsqlParameter.Value = userId;

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DiGi.Node.Classes.Node? node = npgsqlDataReader.Node();

                    if (node is not null)
                    {
                        nodes.Add(node);
                    }
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            return nodes;
        }
    }
}