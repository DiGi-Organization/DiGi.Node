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
        /// Gets the package with the given id that this account may see, disabled ones included: the caller tells a disabled version from a missing one.
        /// <para>A package is visible to an account when it is public (<c>owner_user_id IS NULL</c>) or owned by that account; the <c>disabled_at</c> column is read but never filtered on.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="packageId">The id of the package.</param>
        /// <param name="userId">The account that asks for it.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The package, or null when the input is empty, when no row matches, when the table is missing, or without a connection.</returns>
        public static async Task<DiGi.Node.Classes.NodePackage?> NodePackageAsync(this NpgsqlConnection? npgsqlConnection, Guid packageId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || packageId == Guid.Empty)
            {
                return null;
            }

            string commandText = $@"
                SELECT p.id, p.sha256, p.manifest, p.created_at, p.disabled_at
                FROM {Constants.TableName.Package} p
                WHERE p.id = @id AND (p.owner_user_id IS NULL OR p.owner_user_id = @user_id)
                LIMIT 1;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = packageId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                return Create.NodePackage(npgsqlDataReader);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}