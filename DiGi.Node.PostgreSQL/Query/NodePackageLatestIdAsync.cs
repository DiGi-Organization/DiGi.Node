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
        /// Gets the id of the newest enabled version of a script: among the package rows with the given name that are not disabled and that this user owns (or that no user owns), the one with the latest created_at, ties broken by id.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="name">The name of the script.</param>
        /// <param name="userId">The user whose owned rows count alongside the rows owned by no user.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id, or null when no enabled row matches, when the input is blank, when the table is missing, or without a connection.</returns>
        public static async Task<Guid?> NodePackageLatestIdAsync(this NpgsqlConnection? npgsqlConnection, string? name, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            string commandText = $@"
                SELECT id
                FROM {Constants.TableName.Package}
                WHERE name = @name AND disabled_at IS NULL AND (owner_user_id IS NULL OR owner_user_id = @user_id)
                ORDER BY created_at DESC, id DESC
                LIMIT 1;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = name });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                return npgsqlDataReader["id"] is Guid id ? id : null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}