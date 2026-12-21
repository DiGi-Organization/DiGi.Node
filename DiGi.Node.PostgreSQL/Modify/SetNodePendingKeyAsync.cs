using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Registers the new key of a machine as pending, ready for its confirmation (04 §2.1 rule 6).
        /// <para>A repeat with the same key keeps its <c>pending_since</c> until it lapses, after which the waiting starts again; a different key replaces the pending one. A key that is already another machine's is refused.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The machine that rotates its key.</param>
        /// <param name="newPublicKey">The public part of the new key, SPKI Base64.</param>
        /// <param name="newKeyKind">Where the new key is kept.</param>
        /// <param name="publicKey">The current key the rotation was signed with; when it is no longer the machine's key nothing is stored. Null does not compare.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the pending key was stored, false when the machine is missing or revoked, its current key has changed or the new key is taken, or null without a connection or tables, or on invalid input.</returns>
        public static async Task<bool?> SetNodePendingKeyAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, string? newPublicKey, DiGi.Node.Enums.NodeKeyKind newKeyKind, string? publicKey = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (nodeId == Guid.Empty || string.IsNullOrWhiteSpace(newPublicKey) || newKeyKind == DiGi.Node.Enums.NodeKeyKind.Undefined)
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Node}
                SET pending_public_key = @new_public_key, pending_key_kind = @new_key_kind,
                    pending_since = CASE WHEN pending_public_key = @new_public_key AND pending_since > now() - @max_age THEN pending_since ELSE now() END
                WHERE id = @id AND revoked_at IS NULL
                  AND (@public_key IS NULL OR public_key = @public_key)
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Node} other WHERE other.id <> @id AND other.public_key = @new_public_key);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_public_key", NpgsqlDbType.Text) { Value = newPublicKey });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_key_kind", NpgsqlDbType.Smallint) { Value = (short)newKeyKind });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("public_key", NpgsqlDbType.Text) { Value = (object?)publicKey ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.PendingKey });

            try
            {
                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                // The key is another machine's.
                return false;
            }
        }
    }
}
