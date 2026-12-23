using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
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
        /// Makes an uploaded artifact visible: its file, its row and the reference of the account, all or none (18 §4.2). The caller has checked the content.
        /// <para>Bytes the server already holds keep their first file, unless that file is gone. The answer does not say which it was, so it tells nothing about other accounts (18 §4.3).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="uploadId">The upload.</param>
        /// <param name="userId">The account that gets the reference.</param>
        /// <param name="claimId">The claim whose output it is, or null for an upload of the user.</param>
        /// <param name="nodeArtifactContentResult">What the check of the content found; its id must be the promised one.</param>
        /// <param name="storedSha256">The SHA-256 of the joined file.</param>
        /// <param name="storedBytes">The size of the joined file.</param>
        /// <param name="func_Place">Puts the joined file in its place. It is told whether the artifact has a row, and then may leave a file that is there; it answers whether it placed its own. It runs under the lock of the artifact.</param>
        /// <param name="nodeArtifactRole">What the artifact is for the account.</param>
        /// <param name="workflowId">The workflow that made it, whose end decides how long it is kept, or null.</param>
        /// <param name="expiresAt">When the reference ends, or null while its workflow runs. An existing reference is never shortened.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of it, with the artifact when it is visible. An upload that was committed before gives the same answer again.</returns>
        public static async Task<NodeArtifactCommitResult> CommitNodeArtifactUploadAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid uploadId,
            int userId,
            Guid? claimId,
            NodeArtifactContentResult? nodeArtifactContentResult,
            string? storedSha256,
            long storedBytes,
            Func<bool, bool>? func_Place,
            NodeArtifactRole nodeArtifactRole,
            Guid? workflowId,
            DateTimeOffset? expiresAt,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeArtifactContentResult is null || nodeArtifactContentResult.Message is not null || storedSha256 is null || func_Place is null)
            {
                return new NodeArtifactCommitResult(NodeArtifactOutcome.Undefined, null);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@account), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            if (await npgsqlConnection.NodeArtifactUploadAsync(uploadId, userId, claimId, true, commandTimeout, cancellationToken) is not NodeArtifactUpload nodeArtifactUpload)
            {
                return new NodeArtifactCommitResult(NodeArtifactOutcome.NotFound, null);
            }

            string sha256 = nodeArtifactUpload.Sha256;
            if (nodeArtifactUpload.IsCommitted)
            {
                return new NodeArtifactCommitResult(NodeArtifactOutcome.Done, await npgsqlConnection.NodeArtifactResultAsync(sha256, commandTimeout, cancellationToken));
            }

            if (!string.Equals(nodeArtifactContentResult.Sha256, sha256, StringComparison.Ordinal))
            {
                return new NodeArtifactCommitResult(NodeArtifactOutcome.Conflict, null);
            }

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@artifact), hashtext(left(@sha256, 2)));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("artifact", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Artifact });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // The file first: a row without its file would be worse than a file without its row, which the next upload replaces.
            bool hasRow = await npgsqlConnection.NodeArtifactResultAsync(sha256, commandTimeout, cancellationToken) is not null;
            if (func_Place(hasRow))
            {
                string commandText_Artifact = $@"
                    INSERT INTO {Constants.TableName.Artifact} (sha256, kind, type_names, element_count, stored_sha256, stored_bytes, content_bytes)
                    VALUES (@sha256, @kind, @type_names, @element_count, @stored_sha256, @stored_bytes, @content_bytes)
                    ON CONFLICT (sha256) DO UPDATE SET stored_sha256 = excluded.stored_sha256, stored_bytes = excluded.stored_bytes;";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Artifact, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("kind", NpgsqlDbType.Smallint) { Value = (short)nodeArtifactUpload.Kind });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("type_names", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = (object?)nodeArtifactContentResult.TypeNames?.ToArray() ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("element_count", NpgsqlDbType.Integer) { Value = (object?)nodeArtifactContentResult.ElementCount ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("stored_sha256", NpgsqlDbType.Text) { Value = storedSha256 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("stored_bytes", NpgsqlDbType.Bigint) { Value = storedBytes });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("content_bytes", NpgsqlDbType.Bigint) { Value = nodeArtifactContentResult.ContentBytes });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // A reference that is still in use keeps its role and its workflow; only the time and the names follow the newest upload.
            // An intermediate artifact that the user uploads is wanted for longer than its workflow, so it is one no more.
            string commandText = $@"
                INSERT INTO {Constants.TableName.ArtifactReference} AS r (owner_user_id, sha256, media_type, file_name, workflow_id, role, expires_at, released_at)
                VALUES (@user_id, @sha256, @media_type, @file_name, @workflow_id, @role, @expires_at, CASE WHEN @expires_at IS NULL THEN NULL ELSE now() END)
                ON CONFLICT (owner_user_id, sha256) DO UPDATE SET
                    media_type = COALESCE(excluded.media_type, r.media_type),
                    file_name = COALESCE(excluded.file_name, r.file_name),
                    workflow_id = CASE WHEN r.expires_at <= now() AND NOT r.pinned THEN excluded.workflow_id ELSE COALESCE(r.workflow_id, excluded.workflow_id) END,
                    role = CASE WHEN (r.expires_at <= now() AND NOT r.pinned) OR (r.role = {(int)NodeArtifactRole.Intermediate} AND excluded.role = {(int)NodeArtifactRole.Input}) THEN excluded.role ELSE r.role END,
                    expires_at = CASE WHEN r.expires_at IS NULL OR excluded.expires_at IS NULL THEN NULL ELSE GREATEST(r.expires_at, excluded.expires_at) END,
                    released_at = COALESCE(excluded.released_at, r.released_at);

                UPDATE {Constants.TableName.ArtifactUpload} SET committed_at = now(), updated_at = now(), parts = '[]' WHERE id = @id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = uploadId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("media_type", NpgsqlDbType.Text) { Value = (object?)nodeArtifactUpload.MediaType ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("file_name", NpgsqlDbType.Text) { Value = (object?)nodeArtifactUpload.FileName ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = (object?)workflowId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("role", NpgsqlDbType.Smallint) { Value = (short)nodeArtifactRole });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("expires_at", NpgsqlDbType.TimestampTz) { Value = (object?)expiresAt?.UtcDateTime ?? DBNull.Value });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            NodeArtifactResult? nodeArtifactResult = await npgsqlConnection.NodeArtifactResultAsync(sha256, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeArtifactCommitResult(NodeArtifactOutcome.Done, nodeArtifactResult);
        }
    }
}
