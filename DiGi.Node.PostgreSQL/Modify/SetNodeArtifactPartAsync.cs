using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Records a received part of an upload, while it stays within the limits. A part with the same number is replaced, so a part sent twice is kept once.
        /// <para>The limits are counted again here, under the lock of the account, because several parts may arrive at once.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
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
        public static async Task<NodeArtifactOutcome> SetNodeArtifactPartAsync(
            this NpgsqlConnection? npgsqlConnection,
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
            if (npgsqlConnection is null || nodeArtifactPart is null)
            {
                return NodeArtifactOutcome.Undefined;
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
                return NodeArtifactOutcome.NotFound;
            }

            if (nodeArtifactUpload.IsCommitted)
            {
                return NodeArtifactOutcome.Conflict;
            }

            List<NodeArtifactPart> nodeArtifactParts = [.. nodeArtifactUpload.Parts.Where(x => x.Number != nodeArtifactPart.Number), nodeArtifactPart];
            if (nodeArtifactParts.Sum(x => x.StoredBytes) > DiGi.Node.Constants.Limit.ArtifactStoredBytes || nodeArtifactParts.Sum(x => x.ContentBytes) > DiGi.Node.Constants.Limit.ArtifactContentBytes)
            {
                return NodeArtifactOutcome.TooLarge;
            }

            long addedBytes = nodeArtifactPart.StoredBytes - nodeArtifactUpload.Parts.Where(x => x.Number == nodeArtifactPart.Number).Sum(x => x.StoredBytes);
            if (outputBytes is long outputBytes_Temp && await npgsqlConnection.NodeJobOutputBytesAsync(claimId, commandTimeout, cancellationToken) + addedBytes > outputBytes_Temp)
            {
                return NodeArtifactOutcome.OutputLimitExceeded;
            }

            NodeArtifactUsage nodeArtifactUsage = (await npgsqlConnection.NodeArtifactUsageAsync(userId, commandTimeout, cancellationToken))!;
            if (nodeArtifactUsage.UploadBytes + addedBytes > DiGi.Node.Constants.Limit.ArtifactUploadBytes)
            {
                return NodeArtifactOutcome.LimitReached;
            }

            if (nodeArtifactUsage.ReferenceBytes + nodeArtifactUsage.UploadBytes + (isReserved ? 0 : nodeArtifactUsage.ReservedBytes) + addedBytes > quotaBytes)
            {
                return NodeArtifactOutcome.QuotaExceeded;
            }

            JsonArray jsonArray = [];
            foreach (NodeArtifactPart nodeArtifactPart_Temp in nodeArtifactParts)
            {
                jsonArray.Add(new JsonObject { ["number"] = nodeArtifactPart_Temp.Number, ["storedBytes"] = nodeArtifactPart_Temp.StoredBytes, ["contentBytes"] = nodeArtifactPart_Temp.ContentBytes, ["sha256"] = nodeArtifactPart_Temp.Sha256 });
            }

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.ArtifactUpload} SET parts = @parts, updated_at = now() WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = uploadId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("parts", NpgsqlDbType.Jsonb) { Value = jsonArray.ToJsonString() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            action_Place?.Invoke();
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return NodeArtifactOutcome.Done;
        }
    }
}
