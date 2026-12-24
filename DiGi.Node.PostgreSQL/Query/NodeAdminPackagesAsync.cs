using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads every package for the operator (04, operator routes, D92): the system packages and those of accounts, the withdrawn ones too. Neither the content of a package nor its manifest, signature or source is read.
        /// <para>A database that no write has upgraded yet has no column of stops and answers without one: it recorded none.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The packages ordered by name, then created_at descending, then id, or an empty list when the table is missing, or null without a connection.</returns>
        public static async Task<List<NodeAdminPackage>?> NodeAdminPackagesAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            bool hasStoppedAt;
            await using (NpgsqlCommand npgsqlCommand = new("SELECT EXISTS (SELECT 1 FROM information_schema.columns WHERE (table_schema, table_name, column_name) = ('node', 'package', 'stopped_at'));", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                hasStoppedAt = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }

            string commandText = $@"
                SELECT id, name, version, sha256, trust, owner_user_id, owner_email, created_at, disabled_at, {(hasStoppedAt ? "stopped_at" : "NULL::timestamptz AS stopped_at")}
                FROM {Constants.TableName.Package}
                ORDER BY name, created_at DESC, id;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                List<NodeAdminPackage> result = [];
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add(new NodeAdminPackage(
                        (Guid)npgsqlDataReader["id"],
                        npgsqlDataReader["name"] as string,
                        npgsqlDataReader["version"] as string,
                        npgsqlDataReader["sha256"] as string,
                        (PackageTrust)(short)npgsqlDataReader["trust"],
                        npgsqlDataReader["owner_user_id"] is int userId ? new NodeUser(userId, npgsqlDataReader["owner_email"] as string) : null,
                        npgsqlDataReader["created_at"] is DateTime createdAt ? new DateTimeOffset(createdAt) : null,
                        npgsqlDataReader["disabled_at"] is DateTime disabledAt ? new DateTimeOffset(disabledAt) : null,
                        npgsqlDataReader["stopped_at"] is DateTime stoppedAt ? new DateTimeOffset(stoppedAt) : null));
                }

                return result;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}
