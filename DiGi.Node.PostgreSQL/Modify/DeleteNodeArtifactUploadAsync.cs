using DiGi.Node.PostgreSQL.Classes;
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
        /// Deletes an unfinished upload whose content was refused. Its files are deleted by the caller.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="uploadId">The upload, which the caller has checked to be its own.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was deleted; false when it is gone or committed, or without a connection.</returns>
        public static async Task<bool> DeleteNodeArtifactUploadAsync(this NpgsqlConnection? npgsqlConnection, Guid uploadId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            await using NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.ArtifactUpload} WHERE id = @id AND committed_at IS NULL;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = uploadId });
            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 0;
        }
    }
}
