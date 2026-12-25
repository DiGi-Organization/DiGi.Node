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
        /// Tells the user once that an access token wanted to cancel a job or a workflow it may not cancel without asking
        /// (19 §5). A token that asks again gets the same answer and no second notice.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job, or null for a workflow.</param>
        /// <param name="workflowId">The workflow, or null for a job.</param>
        /// <param name="tokenName">The name of the token.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when a notice was written.</returns>
        public static async Task<bool> InsertNodeCancelRequestEventAsync(this NpgsqlConnection? npgsqlConnection, Guid? jobId, Guid? workflowId, string? tokenName, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || (jobId is null) == (workflowId is null))
            {
                return false;
            }

            string source = jobId is not null
                ? $@"SELECT gen_random_uuid(), j.user_id, j.email, @type, @severity, @actor, j.id, NULL::uuid, jsonb_build_object('packageName', p.name, 'packageVersion', p.version, 'tokenName', @token_name)
                     FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                     WHERE j.id = @id AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Event} e WHERE e.job_id = j.id AND e.type = @type)"
                : $@"SELECT gen_random_uuid(), w.owner_user_id, w.owner_email, @type, @severity, @actor, NULL::uuid, w.id, jsonb_build_object('workflowName', w.definition ->> 'Name', 'workflowVersion', w.definition ->> 'Version', 'tokenName', @token_name)
                     FROM {Constants.TableName.Workflow} w
                     WHERE w.id = @id AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Event} e WHERE e.workflow_id = w.id AND e.type = @type)";

            await using NpgsqlCommand npgsqlCommand = new($"INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, job_id, workflow_id, data) {source};", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = (jobId ?? workflowId)!.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)NodeEventType.CancelRequested });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Notice });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)NodeEventActor.AccessToken });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_name", NpgsqlDbType.Text) { Value = (object?)tokenName ?? DBNull.Value });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
