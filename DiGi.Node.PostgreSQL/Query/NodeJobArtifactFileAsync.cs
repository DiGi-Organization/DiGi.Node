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
        /// Gets an input artifact of a job, which is all a job token may download (18 §4.3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="jobId">The job of the token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact, or null when it is no input of the job, whether or not it exists; null without a connection.</returns>
        public static async Task<NodeArtifactFile?> NodeJobArtifactFileAsync(this NpgsqlConnection? npgsqlConnection, string? sha256, Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !DiGi.Node.Query.IsSha256(sha256))
            {
                return null;
            }

            string commandText = $@"
                SELECT a.sha256, a.stored_sha256
                FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Artifact} a ON a.sha256 = @sha256
                WHERE j.id = @job_id AND @sha256 = ANY (j.input_artifacts);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            return await npgsqlDataReader.ReadAsync(cancellationToken) ? new NodeArtifactFile((string)npgsqlDataReader["sha256"], (string)npgsqlDataReader["stored_sha256"], null) : null;
        }
    }
}
