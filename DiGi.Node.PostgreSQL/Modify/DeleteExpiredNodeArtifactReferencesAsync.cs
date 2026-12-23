using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Ends the hold of accounts on artifacts whose time is over (18 §4.3). Pinned ones stay. The files follow with <see cref="DeleteNodeArtifactsAsync"/>.
        /// <para>The dates are first reckoned anew from the periods that hold now, those of an account included, so a period that was made longer or shorter counts for what is stored already (24 §7). Without readable settings nothing is deleted.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="isFull">True to reckon every date anew, false for those only that seem to be over.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The ids of the artifacts an account no longer holds, each once, or null when nothing could be done.</returns>
        public static async Task<List<string>?> DeleteExpiredNodeArtifactReferencesAsync(this NpgsqlConnection? npgsqlConnection, bool isFull = true, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken)
                || await npgsqlConnection.NodeSettingResultsAsync(null, commandTimeout: commandTimeout, cancellationToken: cancellationToken) is not List<NodeSettingResult> nodeSettingResults)
            {
                return null;
            }

            // Accounts with their own period; everybody else takes the platform's.
            List<int> userIds = await UserIdsAsync($"SELECT DISTINCT user_id FROM {Constants.TableName.Setting} WHERE key = 'retention.outputDays' AND user_id IS NOT NULL;");
            List<(int? UserId, long Days)> periods = [(null, nodeSettingResults.First(x => x.Key == "retention.outputDays").Value)];
            foreach (int userId in userIds)
            {
                if (await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken) is not List<NodeSettingResult> nodeSettingResults_User)
                {
                    return null;
                }

                periods.Add((userId, nodeSettingResults_User.First(x => x.Key == "retention.outputDays").Value));
            }

            foreach ((int? userId, long days) in periods)
            {
                string commandText = $@"
                    UPDATE {Constants.TableName.ArtifactReference} r SET expires_at = d.expires_at
                    FROM (SELECT owner_user_id, sha256, released_at + CASE WHEN role = {(int)NodeArtifactRole.Intermediate} THEN @intermediate ELSE @output END AS expires_at
                          FROM {Constants.TableName.ArtifactReference}
                          WHERE expires_at IS NOT NULL AND released_at IS NOT NULL AND (@is_full OR expires_at <= now())
                            AND {(userId is null ? "owner_user_id <> ALL (@user_ids)" : "owner_user_id = @user_id")}) d
                    WHERE r.owner_user_id = d.owner_user_id AND r.sha256 = d.sha256 AND r.expires_at IS NOT NULL AND r.expires_at <> d.expires_at;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("is_full", NpgsqlDbType.Boolean) { Value = isFull });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds.ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId ?? 0 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("intermediate", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(nodeSettingResults.First(x => x.Key == "retention.intermediateDays").Value) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("output", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(days) });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            HashSet<string> result = new(StringComparer.Ordinal);
            foreach (int userId in await UserIdsAsync($"SELECT DISTINCT owner_user_id FROM {Constants.TableName.ArtifactReference} WHERE expires_at <= now() AND NOT pinned;"))
            {
                // Under the lock of the account, so a workflow that is being started or takes an earlier result either finds the artifact and keeps it, or does not find it.
                await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
                await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

                await using (NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.ArtifactReference} WHERE owner_user_id = @user_id AND expires_at <= now() AND NOT pinned RETURNING sha256;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        result.Add(npgsqlDataReader.GetString(0));
                    }
                }

                await npgsqlTransaction.CommitAsync(cancellationToken);
            }

            return [.. result];

            async Task<List<int>> UserIdsAsync(string commandText)
            {
                List<int> userIds_Read = [];
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    userIds_Read.Add(npgsqlDataReader.GetInt32(0));
                }

                return userIds_Read;
            }
        }
    }
}
