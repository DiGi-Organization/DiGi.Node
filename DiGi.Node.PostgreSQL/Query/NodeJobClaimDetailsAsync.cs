using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the pieces of the answer to a claim of a job (04 §4.1) that the row of <c>node.job</c> does not carry, for the machine that holds the claim.
        /// <para>One read joins the job with its package and with the access row of the job owner to the claiming machine. It fills <see cref="NodeJobClaimDetails.Package"/> (the SHA-256 of the ZIP, the trust level and the entry point of the manifest), <see cref="NodeJobClaimDetails.Execution"/> (the stored idempotence and attempt columns of <c>node.package</c>, which are the manifest's asks after the caps of the server, with the promises of the manifest), <see cref="NodeJobClaimDetails.Limits"/> (the wall clock and the output of the manifest, the raised memory limit of the job or the memory limit of the package), <see cref="NodeJobClaimDetails.Reservation"/> (the booked columns of the job with the processes of the package), <see cref="NodeJobClaimDetails.JobOwner"/> and <see cref="NodeJobClaimDetails.Capabilities"/> (the capabilities of the manifest). Two pieces no row stores and this method therefore never fills: the SHA-256 of the manifest (<see cref="DiGi.Node.Classes.NodePackageReference.ManifestSha256"/>) and a per-job processor cap (<see cref="DiGi.Node.Classes.NodeJobLimits.MaxCpuPercent"/>) are always null.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job the machine claimed.</param>
        /// <param name="nodeId">The machine that holds the claim; its access row gives the owner.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The details of the claim answer, or null when there is no such job, when an identifier is empty, when the table is missing, or without a connection.</returns>
        public static async Task<NodeJobClaimDetails?> NodeJobClaimDetailsAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobId == Guid.Empty || nodeId == Guid.Empty)
            {
                return null;
            }

            string commandText = $@"
                SELECT j.user_id, j.memory_limit_mib AS job_memory_limit_mib,
                       j.reserved_threads, j.reserved_memory_mib, j.reserved_disk_gib,
                       p.id AS package_id, p.sha256, p.trust, p.manifest, p.idempotent, p.max_attempts, p.processes, p.memory_limit_mib AS package_memory_limit_mib,
                       a.id AS access_id, a.role, a.email AS access_email, a.accepted_at
                FROM {Constants.TableName.Job} j
                LEFT JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                LEFT JOIN {Constants.TableName.NodeAccess} a ON a.node_id = @node_id AND a.user_id = j.user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
                WHERE j.id = @id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                // The manifest carries the entry point, the promises of the execution rules, the limits and the capabilities.
                DiGi.Node.Classes.PackageManifest? packageManifest = npgsqlDataReader["manifest"] is string manifestText
                    ? new DiGi.Node.Classes.PackageManifest(JsonNode.Parse(manifestText) as JsonObject)
                    : null;

                DiGi.Node.Classes.NodePackageReference? nodePackageReference = npgsqlDataReader["package_id"] is Guid
                    ? new DiGi.Node.Classes.NodePackageReference(npgsqlDataReader["sha256"] as string, null, (DiGi.Node.Enums.PackageTrust)(short)npgsqlDataReader["trust"], packageManifest?.EntryPoint)
                    : null;

                // The execution rules as they count: the stored columns are the manifest's asks after the caps of the server (18 §3), the promises come from the manifest.
                DiGi.Node.Classes.PackageExecution? packageExecution = npgsqlDataReader["package_id"] is Guid
                    ? new DiGi.Node.Classes.PackageExecution(npgsqlDataReader["idempotent"] is true, packageManifest?.Execution?.Deterministic ?? false, npgsqlDataReader["max_attempts"] as int? ?? 0, packageManifest?.Execution?.Checkpoints ?? false)
                    : null;

                // The limits: the raised memory limit of the job falls back to the limit of the package, the wall clock and the output are declared by the manifest.
                DiGi.Node.Classes.NodeJobLimits? nodeJobLimits = npgsqlDataReader["package_id"] is Guid
                    ? new DiGi.Node.Classes.NodeJobLimits(packageManifest?.Limits?.WallClockMinutes, (npgsqlDataReader["job_memory_limit_mib"] as int?) ?? (npgsqlDataReader["package_memory_limit_mib"] as int?), null, packageManifest?.Limits?.OutputMiB)
                    : null;

                // What the claim booked on the job row; the processes come from the package, where null means 1.
                DiGi.Node.Classes.NodeJobReservation nodeJobReservation = new(npgsqlDataReader["reserved_threads"] as int? ?? 0, npgsqlDataReader["reserved_memory_mib"] as int? ?? 0, npgsqlDataReader["reserved_disk_gib"] as int? ?? 0, npgsqlDataReader["processes"] as int? ?? 1);

                // The owner as the claiming machine sees it: its access row to that machine, with the masked display copy of 15 §7. No row, no owner piece.
                DiGi.Node.Classes.NodeJobOwner? nodeJobOwner = null;
                if (npgsqlDataReader["access_id"] is Guid accessId)
                {
                    bool isNodeOwner = (DiGi.Node.Enums.NodeAccessRole)(short)npgsqlDataReader["role"] == DiGi.Node.Enums.NodeAccessRole.Owner;
                    DateTimeOffset? acceptedAt = npgsqlDataReader["accepted_at"] is DateTime acceptedAtDateTime ? new DateTimeOffset(acceptedAtDateTime) : null;
                    nodeJobOwner = new DiGi.Node.Classes.NodeJobOwner(isNodeOwner, MaskedEmail(npgsqlDataReader["access_email"] as string), accessId, acceptedAt);
                }

                List<string>? capabilities = packageManifest?.Capabilities;

                return new NodeJobClaimDetails(nodePackageReference, packageExecution, nodeJobLimits, nodeJobReservation, nodeJobOwner, capabilities);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }

            // The masked display copy of 15 §7: the first character of the local part, an ellipsis (U+2026), '@', an ellipsis, and the last part of the domain. A malformed address is unknown and stays null.
            string? MaskedEmail(string? email)
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return null;
                }

                int atIndex = email.IndexOf('@');
                if (atIndex < 1 || atIndex == email.Length - 1)
                {
                    return null;
                }

                ReadOnlySpan<char> domain = email.AsSpan(atIndex + 1);
                int dotIndex = domain.LastIndexOf('.');
                ReadOnlySpan<char> suffix = dotIndex < 0 ? domain : domain.Slice(dotIndex + 1);
                return string.Concat(email.AsSpan(0, 1), "\u2026@\u2026".AsSpan(), suffix);
            }
        }
    }
}
