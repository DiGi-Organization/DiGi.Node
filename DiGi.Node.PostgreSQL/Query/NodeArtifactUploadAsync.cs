using DiGi.Node.PostgreSQL.Classes;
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
        /// Gets an upload of an account, or of one claim of a job.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="uploadId">The upload.</param>
        /// <param name="userId">The account.</param>
        /// <param name="claimId">The claim whose output it must be, or null for an upload of the user.</param>
        /// <param name="isLocked">Holds the row until the transaction ends.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The upload, or null when it does not exist for the account and the claim, or without a connection.</returns>
        public static async Task<NodeArtifactUpload?> NodeArtifactUploadAsync(this NpgsqlConnection? npgsqlConnection, Guid uploadId, int userId, Guid? claimId, bool isLocked = false, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $"SELECT * FROM {Constants.TableName.ArtifactUpload} WHERE id = @id AND user_id = @user_id AND claim_id IS NOT DISTINCT FROM @claim_id{(isLocked ? " FOR UPDATE" : string.Empty)};";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = uploadId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = (object?)claimId ?? DBNull.Value });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            return await npgsqlDataReader.ReadAsync(cancellationToken) ? npgsqlDataReader.NodeArtifactUpload() : null;
        }
    }
}
