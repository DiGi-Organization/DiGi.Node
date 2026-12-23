using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Gets an upload of an account, or of one claim of a job.
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="userId">The account.</param>
        /// <param name="claimId">The claim whose output it must be, or null for an upload of the user.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The upload, or null when it does not exist for the account and the claim, or without a connection.</returns>
        public async Task<NodeArtifactUpload?> NodeArtifactUploadAsync(Guid uploadId, int userId, Guid? claimId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(npgsqlConnection, uploadId, userId, claimId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Gets the size of all stored artifacts and unfinished uploads of all accounts together (18 §4.6).
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The size in bytes, or null without a connection.</returns>
        public async Task<long?> NodeArtifactBytesAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeArtifactBytesAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets an artifact an account may download: one it has a reference of its own for (18 §4.3).
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact, or null when the account has no reference for it or its time is over, whether or not the artifact exists; null without a connection.</returns>
        public async Task<NodeArtifactFile?> NodeArtifactFileAsync(string? sha256, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(npgsqlConnection, sha256, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets an input artifact of a job, which is all a job token may download (18 §4.3).
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="jobId">The job of the token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact, or null when it is no input of the job, whether or not it exists; null without a connection.</returns>
        public async Task<NodeArtifactFile?> NodeJobArtifactFileAsync(string? sha256, Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(npgsqlConnection, sha256, jobId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the job a token acts for at the artifact routes (04 §4.2).
        /// <para>A job token counts only while the job is claimed or running, its lease is alive and its creator has access to the machine. A delivery token counts where it is allowed, for the claim it was issued to.</para>
        /// </summary>
        /// <param name="jobId">The job of the route.</param>
        /// <param name="tokenHash">The SHA-256 of the token.</param>
        /// <param name="isDeliveryAllowed">The answer whether a delivery token counts too, as for an upload.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The job, or null when the token does not count for it or without a connection.</returns>
        public async Task<NodeArtifactJob?> NodeArtifactJobAsync(Guid jobId, string? tokenHash, bool isDeliveryAllowed, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(npgsqlConnection, jobId, tokenHash, isDeliveryAllowed, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets what is known of a stored artifact. It does not ask whose it is, so the caller has checked that before.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact, or null when it is not stored or without a connection.</returns>
        public async Task<NodeArtifactResult?> NodeArtifactResultAsync(string? sha256, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeArtifactResultAsync(npgsqlConnection, sha256, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets which of the given uploads still exist unfinished, so the folders of the others can be deleted.
        /// </summary>
        /// <param name="uploadIds">The uploads.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The unfinished ones among them, or null without a connection; the caller then deletes nothing.</returns>
        public async Task<List<Guid>?> ExistingNodeArtifactUploadIdsAsync(IEnumerable<Guid>? uploadIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.ExistingNodeArtifactUploadIdsAsync(npgsqlConnection, uploadIds, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Starts an upload of an artifact, while the account has room for it (18 §4.2, §4.3).
        /// </summary>
        /// <param name="nodeArtifactUpload">The upload; its parts are not read.</param>
        /// <param name="quotaBytes">What the account may have stored (<c>artifacts.quotaGB</c>).</param>
        /// <param name="isReserved">The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of it.</returns>
        public async Task<NodeArtifactOutcome> InsertNodeArtifactUploadAsync(NodeArtifactUpload? nodeArtifactUpload, long quotaBytes, bool isReserved = false, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeArtifactOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(npgsqlConnection, nodeArtifactUpload, quotaBytes, isReserved, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records a received part of an upload, while it stays within the limits. A part with the same number is replaced, so a part sent twice is kept once.
        /// <para>The limits are counted again here, under the lock of the account, because several parts may arrive at once.</para>
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="userId">The account.</param>
        /// <param name="claimId">The claim whose output it is, or null for an upload of the user.</param>
        /// <param name="nodeArtifactPart">The part.</param>
        /// <param name="action_Place">Puts the received file in its place. It runs last, while the row is held, so the file and the row belong together; when it throws, nothing is recorded.</param>
        /// <param name="quotaBytes">What the account may have stored (<c>artifacts.quotaGB</c>).</param>
        /// <param name="isReserved">The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again.</param>
        /// <param name="outputBytes">The most all outputs of the job may take together, or null for an upload of a user.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of it. Only <see cref="NodeArtifactOutcome.Done"/> has put the file in its place.</returns>
        public async Task<NodeArtifactOutcome> SetNodeArtifactPartAsync(
            Guid uploadId,
            int userId,
            Guid? claimId,
            NodeArtifactPart? nodeArtifactPart,
            Action? action_Place,
            long quotaBytes,
            bool isReserved = false,
            long? outputBytes = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeArtifactOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(npgsqlConnection, uploadId, userId, claimId, nodeArtifactPart, action_Place, quotaBytes, isReserved, outputBytes, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Makes an uploaded artifact visible: its file, its row and the reference of the account, all or none (18 §4.2). The caller has checked the content.
        /// <para>Bytes the server already holds keep their first file, unless that file is gone. The answer does not say which it was, so it tells nothing about other accounts (18 §4.3).</para>
        /// </summary>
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
        public async Task<NodeArtifactCommitResult> CommitNodeArtifactUploadAsync(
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
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeArtifactCommitResult(NodeArtifactOutcome.Undefined, null);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(npgsqlConnection, uploadId, userId, claimId, nodeArtifactContentResult, storedSha256, storedBytes, func_Place, nodeArtifactRole, workflowId, expiresAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Keeps an artifact of an account until it is released, or releases it (18 §4.3).
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="userId">The account.</param>
        /// <param name="pinned">The answer whether it is kept.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the account has the artifact; false when it does not, or its time is over; null without a connection.</returns>
        public async Task<bool?> PinNodeArtifactAsync(string? sha256, int userId, bool pinned, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(npgsqlConnection, sha256, userId, pinned, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes an unfinished upload whose content was refused. Its files are deleted by the caller.
        /// </summary>
        /// <param name="uploadId">The upload, which the caller has checked to be its own.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was deleted; false when it is gone or committed, or without a connection.</returns>
        public async Task<bool> DeleteNodeArtifactUploadAsync(Guid uploadId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactUploadAsync(npgsqlConnection, uploadId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes the uploads nobody finishes any more (18 §4.2): unfinished ones 24 hours after their last part or as soon as their job has ended, and committed ones after 24 hours, those of a job not before it has ended.
        /// <para>An <c>Expired</c> job still takes a late result (D20), so its uploads wait for the 24 hours.</para>
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of deleted rows; 0 without a connection. Their files are deleted by the caller, who asks which uploads still exist.</returns>
        public async Task<int> DeleteExpiredNodeArtifactUploadsAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return 0;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactUploadsAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Ends the hold of accounts on artifacts whose time is over (18 §4.3). Pinned ones stay.
        /// </summary>
        /// <param name="isFull">True to reckon every date anew, false for those only that seem to be over.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The ids of the artifacts an account no longer holds, or null when nothing could be done.</returns>
        public async Task<List<string>?> DeleteExpiredNodeArtifactReferencesAsync(bool isFull = true, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactReferencesAsync(npgsqlConnection, isFull, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes the artifacts of one folder that no account holds any more, each file with its row, and files that have no row (18 §4.3).
        /// </summary>
        /// <param name="prefix">The first two digits of the ids, the name of the folder.</param>
        /// <param name="sha256s_File">The ids of files found in the folder, to look for those without a row; or null.</param>
        /// <param name="func_Delete">Deletes the file of an artifact and answers whether it is gone.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of artifacts deleted, or null when nothing could be done.</returns>
        public async Task<int?> DeleteNodeArtifactsAsync(string? prefix, IEnumerable<string>? sha256s_File, Func<string, bool>? func_Delete, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(npgsqlConnection, prefix, sha256s_File, func_Delete, commandTimeout, cancellationToken);
        }
    }
}
