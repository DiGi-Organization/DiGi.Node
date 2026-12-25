using DiGi.Node.Classes;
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
        /// Says whether a run of an AI subject would pass one of its limits (19 §4). A workflow counts as one job. A request that
        /// waits for an answer is not active; it counts in the hour it was made and against the most requests that wait.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection; the caller holds the lock of the account.</param>
        /// <param name="userId">The account.</param>
        /// <param name="nodeAiRun">The run.</param>
        /// <param name="nodePermissionSettings">The permissions of the subject, which hold its limits.</param>
        /// <param name="isWaiting">Whether the run would wait for an answer.</param>
        /// <param name="isWorkflow">Whether the run is a workflow.</param>
        /// <param name="isNew">Whether the run is a new one; false when a waiting request is being answered, which was counted when made.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when a limit is reached.</returns>
        public static async Task<bool> IsNodeAiLimitReachedAsync(
            this NpgsqlConnection npgsqlConnection,
            int userId,
            NodeAiRun nodeAiRun,
            NodePermissionSettings? nodePermissionSettings,
            bool isWaiting,
            bool isWorkflow,
            bool isNew = true,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            string subject_Job = "user_id = @user_id AND workflow_id IS NULL AND created_by = @created_by AND access_token_id IS NOT DISTINCT FROM @access_token_id";
            string subject_Workflow = "owner_user_id = @user_id AND created_by = @created_by AND access_token_id IS NOT DISTINCT FROM @access_token_id";
            string commandText = $@"
                SELECT
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE {subject_Job} AND status < 10 AND status <> 6)
                        + (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE {subject_Workflow} AND status < 10 AND status <> 6),
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE {subject_Job} AND created_at > now() - interval '1 hour')
                        + (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE {subject_Workflow} AND created_at > now() - interval '1 hour'),
                    (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE {subject_Workflow} AND status = 3),
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND status = 6)
                        + (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND status = 6);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_by", NpgsqlDbType.Smallint) { Value = (short)nodeAiRun.CreatedBy });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_token_id", NpgsqlDbType.Uuid) { Value = (object?)nodeAiRun.AccessTokenId ?? DBNull.Value });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            await npgsqlDataReader.ReadAsync(cancellationToken);

            DiGi.Node.Classes.NodePermissionLimits nodePermissionLimits = nodePermissionSettings.NodePermissionLimits();
            if (isNew && npgsqlDataReader.GetInt64(1) >= nodePermissionLimits.MaxJobsPerHour)
            {
                return true;
            }

            if (isWaiting)
            {
                return npgsqlDataReader.GetInt64(3) >= DiGi.Node.Constants.Limit.AiWaitingRequests;
            }

            return npgsqlDataReader.GetInt64(0) >= nodePermissionLimits.MaxActiveJobs
                || (isWorkflow && npgsqlDataReader.GetInt64(2) >= nodePermissionLimits.MaxRunningWorkflows);
        }
    }
}
