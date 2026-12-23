using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes the artifacts of one folder that no account holds any more, each file with its row, and files that have no row (18 §4.3).
        /// <para>It runs under the lock that a commit takes, so a file that arrives again at the same time is not lost. A row whose file could not be deleted stays for the next time.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="prefix">The first two digits of the ids, the name of the folder.</param>
        /// <param name="sha256s_File">The ids of files found in the folder, to look for those without a row; or null.</param>
        /// <param name="func_Delete">Deletes the file of an artifact and answers whether it is gone.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of artifacts deleted, or null when nothing could be done.</returns>
        public static async Task<int?> DeleteNodeArtifactsAsync(this NpgsqlConnection? npgsqlConnection, string? prefix, IEnumerable<string>? sha256s_File, Func<string, bool>? func_Delete, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || prefix?.Length != 2 || func_Delete is null)
            {
                return null;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@artifact), hashtext(@prefix));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("artifact", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Artifact });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("prefix", NpgsqlDbType.Text) { Value = prefix });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            string commandText = $@"
                SELECT a.sha256 FROM {Constants.TableName.Artifact} a
                WHERE a.sha256 >= @prefix AND a.sha256 < @prefix || 'g' AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.ArtifactReference} r WHERE r.sha256 = a.sha256)
                UNION
                SELECT f.sha256 FROM unnest(@sha256s) AS f(sha256)
                WHERE left(f.sha256, 2) = @prefix AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Artifact} a WHERE a.sha256 = f.sha256);";

            List<string> sha256s = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("prefix", NpgsqlDbType.Text) { Value = prefix });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = (sha256s_File ?? []).ToArray() });
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    sha256s.Add(npgsqlDataReader.GetString(0));
                }
            }

            // The files first: a row that nobody holds and that has no file harms nothing, and goes the next time.
            string[] sha256s_Deleted = [.. sha256s.Where(func_Delete)];
            if (sha256s_Deleted.Length > 0)
            {
                await using NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.Artifact} WHERE sha256 = ANY (@sha256s);", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s_Deleted });
                await npgsqlCommand.ExecuteNonQueryAsync(CancellationToken.None);
            }

            await npgsqlTransaction.CommitAsync(CancellationToken.None);
            return sha256s_Deleted.Length;
        }
    }
}
