using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Gets the signed manifest of a package a machine holds a lease for (04 §4): the bytes exactly as they were received (D6 - the jsonb copy is re-serialised and never signed over) and the signature over them.
        /// <para>The gate is the one of the package download: only a package referenced by a job this machine holds a live lease on answers.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="sha256">The SHA-256 of the package ZIP, lowercase hexadecimal.</param>
        /// <param name="nodeId">The machine that asks.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The manifest and its signature, or null without a live lease, without manifest bytes, when the table is missing, or without a connection.</returns>
        public static async Task<NodeSignedManifestResult?> NodePackageManifestAsync(this NpgsqlConnection? npgsqlConnection, string? sha256, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(sha256) || nodeId == Guid.Empty)
            {
                return null;
            }

            string commandText = $@"
                SELECT p.manifest_bytes, p.signature, p.signature_algorithm
                FROM {Constants.TableName.Package} p
                JOIN {Constants.TableName.Job} j ON j.package_id = p.id
                WHERE p.sha256 = @sha256 AND j.claimed_node_id = @node_id AND j.status IN (2, 3, 4) AND j.claimed_at >= now() - @lease
                LIMIT 1;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("lease", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.Lease });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken) || npgsqlDataReader["manifest_bytes"] is not byte[] manifestBytes)
                {
                    return null;
                }

                // The row keeps the signature and its algorithm but no key id: the tray verifies against the
                // server key list (07 §5), which says which key signed.
                NodeSignatureAlgorithm nodeSignatureAlgorithm = (NodeSignatureAlgorithm)(short)npgsqlDataReader["signature_algorithm"];
                PackageSignature packageSignature = new(nodeSignatureAlgorithm, null, npgsqlDataReader["signature"] is byte[] signature ? System.Convert.ToBase64String(signature) : null);

                return new NodeSignedManifestResult(System.Convert.ToBase64String(manifestBytes), packageSignature);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
