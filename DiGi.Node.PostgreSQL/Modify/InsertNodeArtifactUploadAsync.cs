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
        /// Starts an upload of an artifact, while the account has room for it (18 §4.2, §4.3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeArtifactUpload">The upload; its parts are not read.</param>
        /// <param name="quotaBytes">What the account may have stored (<c>artifacts.quotaGB</c>).</param>
        /// <param name="isReserved">The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of it.</returns>
        public static async Task<NodeArtifactOutcome> InsertNodeArtifactUploadAsync(this NpgsqlConnection? npgsqlConnection, NodeArtifactUpload? nodeArtifactUpload, long quotaBytes, bool isReserved = false, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeArtifactUpload is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeArtifactOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@account), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeArtifactUpload.UserId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            NodeArtifactUsage nodeArtifactUsage = (await npgsqlConnection.NodeArtifactUsageAsync(nodeArtifactUpload.UserId, commandTimeout, cancellationToken))!;
            if (nodeArtifactUsage.UploadCount >= DiGi.Node.Constants.Limit.ArtifactUploads)
            {
                return NodeArtifactOutcome.LimitReached;
            }

            if (nodeArtifactUsage.ReferenceBytes + nodeArtifactUsage.UploadBytes + (isReserved ? 0 : nodeArtifactUsage.ReservedBytes) >= quotaBytes)
            {
                return NodeArtifactOutcome.QuotaExceeded;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.ArtifactUpload} (id, user_id, job_id, claim_id, output_name, media_type, file_name, kind, sha256)
                VALUES (@id, @user_id, @job_id, @claim_id, @output_name, @media_type, @file_name, @kind, @sha256);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeArtifactUpload.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeArtifactUpload.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = (object?)nodeArtifactUpload.JobId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = (object?)nodeArtifactUpload.ClaimId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("output_name", NpgsqlDbType.Text) { Value = (object?)nodeArtifactUpload.OutputName ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("media_type", NpgsqlDbType.Text) { Value = (object?)nodeArtifactUpload.MediaType ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("file_name", NpgsqlDbType.Text) { Value = (object?)nodeArtifactUpload.FileName ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("kind", NpgsqlDbType.Smallint) { Value = (short)nodeArtifactUpload.Kind });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = nodeArtifactUpload.Sha256 });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return NodeArtifactOutcome.Done;
        }
    }
}
