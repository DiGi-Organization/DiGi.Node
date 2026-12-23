using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets which of the given uploads still exist unfinished, so the folders of the others can be deleted.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="uploadIds">The uploads.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The unfinished ones among them, or null without a connection; the caller then deletes nothing.</returns>
        public static async Task<List<Guid>?> ExistingNodeArtifactUploadIdsAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<Guid>? uploadIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || uploadIds is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.ArtifactUpload} WHERE id = ANY (@ids) AND committed_at IS NULL;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = uploadIds.ToArray() });

            List<Guid> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(npgsqlDataReader.GetGuid(0));
            }

            return result;
        }
    }
}
