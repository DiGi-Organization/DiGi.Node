using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the packages an account may run: the rows of the package table that are not disabled and are either system packages or owned by the account.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The identifier of the account whose own packages are included next to the system packages.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The packages ordered by name, then created_at descending, then id, or an empty list when the table is missing, or null without a connection.</returns>
        public static async Task<List<DiGi.Node.Classes.NodePackage>?> NodePackagesAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT p.id, p.sha256, p.manifest, p.created_at, p.disabled_at
                FROM {Constants.TableName.Package} p
                WHERE p.disabled_at IS NULL
                  AND (p.owner_user_id IS NULL OR p.owner_user_id = @user_id)
                ORDER BY p.name, p.created_at DESC, p.id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                List<DiGi.Node.Classes.NodePackage> nodePackages = [];
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DiGi.Node.Classes.NodePackage? nodePackage = Create.NodePackage(npgsqlDataReader);
                    if (nodePackage is not null)
                    {
                        nodePackages.Add(nodePackage);
                    }
                }

                return nodePackages;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}