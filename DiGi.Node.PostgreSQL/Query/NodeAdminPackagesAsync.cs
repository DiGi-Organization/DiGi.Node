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
        /// <para>A system package also carries the 95th percentile of the peak memory of its runs next to its limit, over all accounts and without any of their names (25 §2).</para>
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
                SELECT p.id, p.name, p.version, p.sha256, p.trust, p.owner_user_id, p.owner_email, p.created_at, p.disabled_at, {(hasStoppedAt ? "p.stopped_at" : "NULL::timestamptz AS stopped_at")},
                    p.memory_limit_mib, m.memory_peak_mib, COALESCE(m.memory_measure_count, 0) AS memory_measure_count
                FROM {Constants.TableName.Package} p
                LEFT JOIN (
                    SELECT j.package_id, ceil(percentile_cont(0.95) WITHIN GROUP (ORDER BY c.peak_memory_mib))::integer AS memory_peak_mib, count(*)::integer AS memory_measure_count
                    FROM {Constants.TableName.Job} j
                    JOIN {Constants.TableName.JobClaim} c ON c.job_id = j.id
                    JOIN {Constants.TableName.Package} s ON s.id = j.package_id AND s.trust = {(short)PackageTrust.System}
                    WHERE c.peak_memory_mib > 0
                    GROUP BY j.package_id
                ) m ON m.package_id = p.id
                ORDER BY p.name, p.created_at DESC, p.id;";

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
                        npgsqlDataReader["stopped_at"] is DateTime stoppedAt ? new DateTimeOffset(stoppedAt) : null,
                        npgsqlDataReader["memory_limit_mib"] as int?,
                        npgsqlDataReader["memory_peak_mib"] as int?,
                        (int)npgsqlDataReader["memory_measure_count"]));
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
