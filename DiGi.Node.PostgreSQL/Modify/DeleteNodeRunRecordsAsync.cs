using DiGi.Node.Enums;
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
        /// Removes ended jobs, and their workflow when there is one, with everything that is only theirs (05 §5, D95). It runs inside the transaction of the caller, which holds the lock of the account and has checked that the runs are the account's and have ended.
        /// <para>Gone: the rows with their claims, log and steps, the account's notices about them, their committed uploads, and the references to the files they made or took, kept ones too. The "last run" of a saved setup that pointed here is emptied.</para>
        /// <para>Kept: a file another run of the account has, takes or is just uploading, a file the user uploaded, and the notice that a machine is disputed. The files themselves leave the disk when nothing refers to them, with the next daily sweep.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction.</param>
        /// <param name="userId">The account.</param>
        /// <param name="jobIds">The jobs.</param>
        /// <param name="workflowId">The workflow of the jobs, or null for a job on its own.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the rows are removed; false without a connection or jobs.</returns>
        public static async Task<bool> DeleteNodeRunRecordsAsync(this NpgsqlConnection? npgsqlConnection, int userId, Guid[]? jobIds, Guid? workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobIds is null)
            {
                return false;
            }

            // The files the runs made or took, read before the rows are gone.
            string commandText_Files = $@"
                SELECT ARRAY(
                    SELECT unnest(COALESCE(input_artifacts, '{{}}') || COALESCE(output_artifacts, '{{}}')) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND id = ANY (@job_ids)
                    UNION
                    SELECT unnest(input_artifacts) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND id = @workflow_id
                    UNION
                    SELECT jsonb_array_elements_text(o.value) FROM {Constants.TableName.WorkflowStep} s CROSS JOIN LATERAL jsonb_each(s.outputs) o WHERE s.workflow_id = @workflow_id
                    UNION
                    SELECT sha256 FROM {Constants.TableName.ArtifactUpload} WHERE user_id = @user_id AND job_id = ANY (@job_ids) AND committed_at IS NOT NULL
                    UNION
                    SELECT sha256 FROM {Constants.TableName.ArtifactReference} WHERE owner_user_id = @user_id AND workflow_id = @workflow_id);";

            string[] sha256s;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Files, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = jobIds });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = (object?)workflowId ?? DBNull.Value });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not string[] sha256s_Run)
                {
                    return false;
                }

                sha256s = sha256s_Run;
            }

            // A reference goes when no remaining run has or takes the file, and no job or running workflow is just uploading it.
            string commandText = $@"
                DELETE FROM {Constants.TableName.Event} WHERE recipient_user_id = @user_id AND (job_id = ANY (@job_ids) OR workflow_id = @workflow_id) AND type <> {(int)NodeEventType.NodeResultsDisputed};
                UPDATE {Constants.TableName.Event} SET workflow_id = NULL WHERE recipient_user_id = @user_id AND workflow_id = @workflow_id;
                UPDATE {Constants.TableName.RunSetup} SET last_job_id = NULL WHERE user_id = @user_id AND last_job_id = ANY (@job_ids);
                UPDATE {Constants.TableName.RunSetup} SET last_workflow_id = NULL WHERE user_id = @user_id AND last_workflow_id = @workflow_id;
                DELETE FROM {Constants.TableName.ArtifactUpload} WHERE user_id = @user_id AND job_id = ANY (@job_ids) AND committed_at IS NOT NULL;
                DELETE FROM {Constants.TableName.Job} WHERE user_id = @user_id AND id = ANY (@job_ids);
                DELETE FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND id = @workflow_id;

                WITH used AS (
                    SELECT unnest(input_artifacts) AS sha256 FROM {Constants.TableName.Job} WHERE user_id = @user_id
                    UNION
                    SELECT unnest(output_artifacts) FROM {Constants.TableName.Job} WHERE user_id = @user_id
                    UNION
                    SELECT unnest(input_artifacts) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id
                    UNION
                    SELECT jsonb_array_elements_text(o.value) FROM {Constants.TableName.Workflow} w JOIN {Constants.TableName.WorkflowStep} s ON s.workflow_id = w.id CROSS JOIN LATERAL jsonb_each(s.outputs) o
                    WHERE w.owner_user_id = @user_id
                    UNION
                    SELECT u.sha256 FROM {Constants.TableName.ArtifactUpload} u
                    WHERE u.user_id = @user_id AND u.committed_at IS NOT NULL
                      AND (EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.id = u.job_id AND j.status < 10)
                           OR (u.job_id IS NULL AND u.committed_at >= (SELECT min(created_at) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND status < 10))))
                DELETE FROM {Constants.TableName.ArtifactReference} r
                WHERE r.owner_user_id = @user_id AND r.role <> {(int)NodeArtifactRole.Input}
                  AND r.sha256 = ANY (@sha256s)
                  AND NOT EXISTS (SELECT 1 FROM used WHERE used.sha256 = r.sha256);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = jobIds });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = (object?)workflowId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            return true;
        }
    }
}
