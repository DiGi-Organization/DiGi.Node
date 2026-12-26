using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// The minute's work of the AI permissions beside the jobs (19 §5 and §7, 17 §3.4): ends the waiting workflows nobody
        /// answered in time; closes the decisions about requests that no longer wait; for the tokens that are no longer active, ends their waiting requests and removes their permissions;
        /// and tells the owner once, with a Security event, about each token with a node scope that was created. The tokens are
        /// only told apart when they were read: with none to compare, nothing is ended.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userIds">Only these accounts, or null for all.</param>
        /// <param name="nodeAccessTokens">Every active token with a node scope, or null when they could not be read.</param>
        /// <param name="batchSize">The most accounts or tokens one call handles.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of requests ended and of notices written, or null when the database could not be used.</returns>
        public static async Task<(int ExpiredCount, int NoticeCount)?> SweepNodeAiAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<int>? userIds, IReadOnlyList<NodeAccessToken>? nodeAccessTokens, int batchSize = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            int[]? ids = userIds?.ToArray();
            int expiredCount = 0;
            int noticeCount = 0;

            List<(Guid Id, int UserId)> workflows = [];
            string commandText_Expired = $@"
                SELECT w.id, w.owner_user_id FROM {Constants.TableName.Workflow} w
                WHERE w.status = 6 AND (@user_ids IS NULL OR w.owner_user_id = ANY (@user_ids))
                    AND {DiGi.Node.PostgreSQL.Query.NodeApprovalExpiredCondition("w.owner_user_id", "w.created_at")}
                ORDER BY w.created_at LIMIT @batch_size;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Expired, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    workflows.Add((npgsqlDataReader.GetGuid(0), npgsqlDataReader.GetInt32(1)));
                }
            }

            foreach ((Guid workflowId, int userId) in workflows)
            {
                await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
                await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

                (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, _, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
                if (nodeWorkflowStatus != NodeWorkflowStatus.AwaitingApproval)
                {
                    continue;
                }

                List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, NodeWorkflowStatus.Canceled, NodeJobReason.ApprovalExpired, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                if (nodeWorkflowAdvanceResult.Status != NodeWorkflowStatus.Undefined)
                {
                    await npgsqlTransaction.CommitAsync(cancellationToken);
                    expiredCount++;
                }
            }

            // Requests that end below are closed by the next pass.
            await npgsqlConnection.ResolveNodeDecisionsAsync(ids, commandTimeout, cancellationToken);

            if (nodeAccessTokens is null)
            {
                return (expiredCount, noticeCount);
            }

            Guid[] tokenIds = nodeAccessTokens.Select(x => x.Id).ToArray();

            // The requests of a token that was revoked or has run out.
            List<(int UserId, Guid AccessTokenId)> tokens_Gone = [];
            string commandText_Gone = $@"
                SELECT DISTINCT user_id, access_token_id FROM (
                    SELECT user_id, access_token_id FROM {Constants.TableName.Job} WHERE status = 6 AND access_token_id IS NOT NULL
                    UNION ALL SELECT owner_user_id, access_token_id FROM {Constants.TableName.Workflow} WHERE status = 6 AND access_token_id IS NOT NULL) w
                WHERE (@user_ids IS NULL OR user_id = ANY (@user_ids)) AND access_token_id <> ALL (@token_ids)
                LIMIT @batch_size;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Gone, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = tokenIds });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("batch_size", NpgsqlDbType.Integer) { Value = batchSize });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    tokens_Gone.Add((npgsqlDataReader.GetInt32(0), npgsqlDataReader.GetGuid(1)));
                }
            }

            foreach ((int userId, Guid accessTokenId) in tokens_Gone)
            {
                await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
                await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);
                if (await npgsqlConnection.CancelNodeAiJobsAsync(userId, NodeJobCreator.AccessToken, accessTokenId, true, NodeJobReason.AccessRevoked, NodeEventActor.System, commandTimeout, cancellationToken) is not null)
                {
                    await npgsqlTransaction.CommitAsync(cancellationToken);
                    expiredCount++;
                }
            }

            string commandText_Delete = $@"
                DELETE FROM {Constants.TableName.AiPermission}
                WHERE subject = {(short)NodePermissionSubject.AccessToken} AND access_token_id <> ALL (@token_ids) AND (@user_ids IS NULL OR user_id = ANY (@user_ids));
                DELETE FROM {Constants.TableName.AccessTokenNotice}
                WHERE access_token_id <> ALL (@token_ids) AND (@user_ids IS NULL OR user_id = ANY (@user_ids));";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Delete, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)ids ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = tokenIds });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // Told once: the row that says so and the event are written together.
            HashSet<int>? userIds_Scope = ids is null ? null : [.. ids];
            List<NodeAccessToken> nodeAccessTokens_Scope = nodeAccessTokens.Where(x => x.Email is not null && (userIds_Scope is null || userIds_Scope.Contains(x.UserId))).ToList();
            foreach (NodeAccessToken[] nodeAccessTokens_Batch in nodeAccessTokens_Scope.Chunk(batchSize))
            {
                await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

                HashSet<Guid> tokenIds_New = [];
                string commandText_Insert = $@"
                    INSERT INTO {Constants.TableName.AccessTokenNotice} (access_token_id, user_id)
                    SELECT * FROM unnest(@token_ids, @user_ids)
                    ON CONFLICT (access_token_id) DO NOTHING
                    RETURNING access_token_id;";

                await using (NpgsqlCommand npgsqlCommand = new(commandText_Insert, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeAccessTokens_Batch.Select(x => x.Id).ToArray() });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = nodeAccessTokens_Batch.Select(x => x.UserId).ToArray() });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        tokenIds_New.Add(npgsqlDataReader.GetGuid(0));
                    }
                }

                foreach (NodeAccessToken nodeAccessToken in nodeAccessTokens_Batch.Where(x => tokenIds_New.Contains(x.Id)))
                {
                    JsonObject data = new()
                    {
                        ["tokenName"] = nodeAccessToken.Name,
                        ["scope"] = nodeAccessToken.Scope,
                        ["effectiveAt"] = nodeAccessToken.CreatedAt.ToString("O", System.Globalization.CultureInfo.InvariantCulture),
                    };
                    await npgsqlConnection.InsertNodeEventAsync(new NodeUser(nodeAccessToken.UserId, nodeAccessToken.Email), NodeEventType.AccessTokenCreated, NodeEventSeverity.Security, NodeEventActor.User, data, commandTimeout, cancellationToken);
                    noticeCount++;
                }

                await npgsqlTransaction.CommitAsync(cancellationToken);
            }

            return (expiredCount, noticeCount);
        }
    }
}
