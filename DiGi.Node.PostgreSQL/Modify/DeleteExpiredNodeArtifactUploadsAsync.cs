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
        /// Deletes the uploads nobody finishes any more (18 §4.2): unfinished ones 24 hours after their last part or as soon as their job has ended, and committed ones after 24 hours, those of a job not before it has ended.
        /// <para>An <c>Expired</c> job still takes a late result (D20), so its uploads wait for the 24 hours.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of deleted rows; 0 without a connection. Their files are deleted by the caller, who asks which uploads still exist.</returns>
        public static async Task<int> DeleteExpiredNodeArtifactUploadsAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return 0;
            }

            string commandText = $@"
                DELETE FROM {Constants.TableName.ArtifactUpload} u
                WHERE (u.updated_at < now() - @duration AND (u.committed_at IS NULL OR u.job_id IS NULL OR NOT EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.id = u.job_id AND j.status < 10)))
                   OR (u.committed_at IS NULL AND u.job_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.id = u.job_id AND (j.status < 10 OR j.status = {(int)DiGi.Node.Enums.NodeJobStatus.Expired})));";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("duration", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.ArtifactUpload });
            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
