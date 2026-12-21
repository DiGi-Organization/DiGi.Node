using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the package with the given SHA-256 that a job of this machine needs (04 §4): only a package a live lease of the machine references, never one of a job it does not hold.
        /// <para>The route answers 404 for anything else. The lease of a job is live while the job is claimed, running, or waiting for its acknowledgement of a stop, and its lease has not run out (the same columns and period the sweep of 05 §4 ends a claim on).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="sha256">The SHA-256 of the package ZIP.</param>
        /// <param name="nodeId">The machine that must hold the lease.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The package, or null when no live lease of the machine references it, when the input is blank, when the table is missing, or without a connection.</returns>
        public static async Task<DiGi.Node.Classes.NodePackage?> NodePackageForNodeBySha256Async(this NpgsqlConnection? npgsqlConnection, string? sha256, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(sha256) || nodeId == Guid.Empty)
            {
                return null;
            }

            string commandText = $@"
                SELECT p.id, p.sha256, p.manifest, p.created_at, p.disabled_at
                FROM {Constants.TableName.Package} p
                JOIN {Constants.TableName.Job} j ON j.package_id = p.id
                WHERE p.sha256 = @sha256 AND j.claimed_node_id = @node_id
                  AND j.status IN ({(int)NodeJobStatus.Claimed}, {(int)NodeJobStatus.Running}, {(int)NodeJobStatus.CancelRequested})
                  AND j.claimed_at >= now() - @lease
                LIMIT 1;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("lease", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.Lease });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                string? manifestText = npgsqlDataReader["manifest"] as string;
                DiGi.Node.Classes.PackageManifest? packageManifest = manifestText is null ? null : new DiGi.Node.Classes.PackageManifest(JsonNode.Parse(manifestText) as JsonObject);

                string? sha256_Package = npgsqlDataReader["sha256"] as string;
                DateTimeOffset? createdAt = npgsqlDataReader["created_at"] is DateTime createdAtDateTime ? new DateTimeOffset(createdAtDateTime) : null;
                DateTimeOffset? disabledAt = npgsqlDataReader["disabled_at"] is DateTime disabledAtDateTime ? new DateTimeOffset(disabledAtDateTime) : null;

                return new DiGi.Node.Classes.NodePackage((Guid)npgsqlDataReader["id"], sha256_Package, packageManifest, createdAt, disabledAt);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
