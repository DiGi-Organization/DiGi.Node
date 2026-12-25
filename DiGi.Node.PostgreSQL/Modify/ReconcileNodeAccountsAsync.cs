using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Brings node_main in line with the accounts that exist (05 §1.2). Run it once a day.
        /// <para>The e-mail copies of existing accounts are refreshed, by the account id only. A missing account is marked; after seven days its machines are revoked where it was the last owner, its grants are revoked its unfinished jobs and workflows are canceled and its artifact references expire. One run later its remaining data is deleted, so no row carries its id. An account that is back is unmarked. When the directory cannot be read, nothing changes.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="userDirectory">The directory of the accounts.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What changed, or null when nothing could be done.</returns>
        public static async Task<NodeReconcileResult?> ReconcileNodeAccountsAsync(this NpgsqlConnection? npgsqlConnection, IUserDirectory? userDirectory, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || userDirectory is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            // Every column of schema node that holds an account id.
            List<(string Table, string Column, string? Email)> columns =
            [
                (Constants.TableName.Node, "user_id", "email"),
                (Constants.TableName.NodeAccess, "user_id", "email"),
                (Constants.TableName.NodeAccess, "invited_by_user_id", "invited_by_email"),
                (Constants.TableName.Job, "user_id", "email"),
                (Constants.TableName.Package, "owner_user_id", "owner_email"),
                (Constants.TableName.Event, "recipient_user_id", "recipient_email"),
                (Constants.TableName.Pairing, "approved_user_id", "approved_email"),
                (Constants.TableName.NotificationPreference, "user_id", null),
                (Constants.TableName.Setting, "user_id", null),
                (Constants.TableName.Workflow, "owner_user_id", "owner_email"),
                (Constants.TableName.ArtifactReference, "owner_user_id", null),
                (Constants.TableName.ArtifactUpload, "user_id", null),
                (Constants.TableName.OrphanedAccount, "user_id", null),
                (Constants.TableName.AiPermission, "user_id", "email"),
                (Constants.TableName.AiPause, "user_id", null),
                (Constants.TableName.AccessTokenNotice, "user_id", null),
                (Constants.TableName.RunSetup, "user_id", null),
            ];

            List<int> userIds = [];
            string commandText_Ids = string.Join(" UNION ", columns.Select(x => $"SELECT {x.Column} FROM {x.Table} WHERE {x.Column} IS NOT NULL"));
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Ids, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    userIds.Add(npgsqlDataReader.GetInt32(0));
                }
            }

            List<int> userIds_Existing = [];
            for (int i = 0; i < userIds.Count; i += 1000)
            {
                List<int>? userIds_Batch = await userDirectory.ExistingUserIdsAsync(userIds.Skip(i).Take(1000).ToList(), commandTimeout, cancellationToken);
                if (userIds_Batch is null)
                {
                    return null;
                }

                userIds_Existing.AddRange(userIds_Batch);
            }

            foreach (int userId in userIds_Existing)
            {
                if ((await userDirectory.TryGetUserAsync(userId, commandTimeout, cancellationToken))?.NodeUser?.Email is not string email)
                {
                    continue;
                }

                string commandText_Email = string.Join(" ", columns.Where(x => x.Email is not null).Select(x => $"UPDATE {x.Table} SET {x.Email} = @email WHERE {x.Column} = @user_id;"));

                await using NpgsqlCommand npgsqlCommand = new(commandText_Email, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            int[] userIds_Missing = userIds.Except(userIds_Existing).ToArray();

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // 1. Back again.
            int restoredCount;
            restoredCount = 0;
            foreach (int[] userIds_Batch in userIds_Existing.Chunk(1000))
            {
                await using NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.OrphanedAccount} WHERE user_id = ANY (@user_ids);", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds_Batch });
                restoredCount += await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // 2. Released by an earlier run: delete what is left.
            int[] userIds_Delete = await npgsqlConnection.NodeOrphanedUserIdsAsync(true, commandTimeout, cancellationToken);
            List<string> contentPaths = [];
            if (userIds_Delete.Length != 0)
            {
                string commandText_Delete = $@"
                    DELETE FROM {Constants.TableName.Job} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.Workflow} WHERE owner_user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.RunSetup} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.ArtifactReference} WHERE owner_user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.ArtifactUpload} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.Event} WHERE recipient_user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.NotificationPreference} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.Setting} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.AiPermission} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.AiPause} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.AccessTokenNotice} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.Pairing} WHERE approved_user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.NodeAccess} WHERE user_id = ANY (@user_ids);
                    UPDATE {Constants.TableName.NodeAccess} SET invited_by_user_id = NULL, invited_by_email = NULL WHERE invited_by_user_id = ANY (@user_ids);

                    -- A machine with another owner passes to that owner; otherwise it goes.
                    UPDATE {Constants.TableName.Node} n SET user_id = a.user_id, email = a.email
                    FROM (SELECT DISTINCT ON (node_id) node_id, user_id, email FROM {Constants.TableName.NodeAccess}
                          WHERE role = 1 AND accepted_at IS NOT NULL AND revoked_at IS NULL ORDER BY node_id, accepted_at) a
                    WHERE a.node_id = n.id AND n.user_id = ANY (@user_ids);

                    DELETE FROM {Constants.TableName.Node} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.OrphanedAccount} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.Package} WHERE owner_user_id = ANY (@user_ids) RETURNING content_path;";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Delete, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds_Delete });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                do
                {
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        if (!npgsqlDataReader.IsDBNull(0))
                        {
                            contentPaths.Add(npgsqlDataReader.GetString(0));
                        }
                    }
                }
                while (await npgsqlDataReader.NextResultAsync(cancellationToken));
            }

            // 3. Missing for longer than the grace: end what still runs for the account.
            int[] userIds_Release = await npgsqlConnection.NodeOrphanedUserIdsAsync(false, commandTimeout, cancellationToken);
            if (userIds_Release.Length != 0)
            {
                string commandText_Release = $@"
                    UPDATE {Constants.TableName.NodeAccess} SET revoked_at = now() WHERE user_id = ANY (@user_ids) AND revoked_at IS NULL;

                    UPDATE {Constants.TableName.Node} n SET revoked_at = now()
                    WHERE n.revoked_at IS NULL AND n.user_id = ANY (@user_ids)
                      AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = n.id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL);

                    DELETE FROM {Constants.TableName.NodeSession} WHERE node_id IN (SELECT id FROM {Constants.TableName.Node} WHERE revoked_at IS NOT NULL);

                    UPDATE {Constants.TableName.JobClaim} c SET ended_at = now(), end_status = 12, reason = 20
                    FROM {Constants.TableName.Job} j
                    WHERE j.id = c.job_id AND j.user_id = ANY (@user_ids) AND j.status < 10 AND c.ended_at IS NULL;

                    UPDATE {Constants.TableName.Job} SET status = 12, reason = 20, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL,
                        delivery_token_hash = NULL, delivery_token_claim_id = NULL, delivery_token_expires_at = NULL
                    WHERE user_id = ANY (@user_ids) AND status < 10;

                    UPDATE {Constants.TableName.WorkflowStep} s SET status = 12
                    FROM {Constants.TableName.Workflow} w
                    WHERE w.id = s.workflow_id AND w.owner_user_id = ANY (@user_ids) AND w.status < 10 AND s.status < 10;

                    UPDATE {Constants.TableName.Workflow} SET status = 12, reason = 20, finished_at = now(), reserved_bytes = 0
                    WHERE owner_user_id = ANY (@user_ids) AND status < 10;

                    UPDATE {Constants.TableName.ArtifactReference} SET expires_at = now(), released_at = NULL, pinned = false WHERE owner_user_id = ANY (@user_ids);

                    DELETE FROM {Constants.TableName.Event} WHERE recipient_user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.NotificationPreference} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.Setting} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.AiPermission} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.AiPause} WHERE user_id = ANY (@user_ids);
                    DELETE FROM {Constants.TableName.AccessTokenNotice} WHERE user_id = ANY (@user_ids);
                    UPDATE {Constants.TableName.OrphanedAccount} SET released_at = now() WHERE user_id = ANY (@user_ids);";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Release, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds_Release });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // 4. Newly missing.
            int missingCount;
            await using (NpgsqlCommand npgsqlCommand = new($"INSERT INTO {Constants.TableName.OrphanedAccount} (user_id) SELECT unnest(@user_ids) ON CONFLICT DO NOTHING;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds_Missing.Except(userIds_Delete).ToArray() });
                missingCount = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            // Files after the commit: a row without its file would be worse than a file without its row.
            foreach (string contentPath in contentPaths)
            {
                try
                {
                    File.Delete(contentPath);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Serilog.Modify.Log(exception, "{Method}: the package file {ContentPath} was not deleted", nameof(ReconcileNodeAccountsAsync), contentPath);
                }
            }

            return new NodeReconcileResult(missingCount, restoredCount, userIds_Release.Length, userIds_Delete.Length);
        }
    }
}
