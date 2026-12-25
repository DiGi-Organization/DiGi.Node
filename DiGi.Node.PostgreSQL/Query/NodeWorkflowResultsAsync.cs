using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads workflows of an account, the newest first.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="count">The largest number to read.</param>
        /// <param name="nodeWorkflowStatus">The status to read, or null for all.</param>
        /// <param name="workflowId">The only workflow to read, or null for all.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflows, or null without a connection.</returns>
        public static async Task<List<NodeWorkflowResult>?> NodeWorkflowResultsAsync(this NpgsqlConnection? npgsqlConnection, int userId, int count, NodeWorkflowStatus? nodeWorkflowStatus = null, Guid? workflowId = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT w.id, w.definition ->> 'Name' AS name, w.definition ->> 'Version' AS version, w.status, w.reason, w.target, w.node_id, w.created_at, w.finished_at, w.created_by, w.permission::text AS permission, w.trial, w.estimate::text AS estimate, s.step_count, s.ended_count,
                    (SELECT COALESCE(sum(j.element_count), 0) FROM {Constants.TableName.Job} j WHERE j.workflow_id = w.id AND j.status IN (11, 13))::integer AS failed_count
                FROM {Constants.TableName.Workflow} w
                CROSS JOIN LATERAL (SELECT count(*)::integer AS step_count, count(*) FILTER (WHERE status >= 10)::integer AS ended_count FROM {Constants.TableName.WorkflowStep} WHERE workflow_id = w.id) s
                WHERE w.owner_user_id = @user_id AND (@status IS NULL OR w.status = @status) AND (@id IS NULL OR w.id = @id)
                ORDER BY w.created_at DESC, w.id
                LIMIT @count;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = nodeWorkflowStatus is null ? DBNull.Value : (short)nodeWorkflowStatus });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = (object?)workflowId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("count", NpgsqlDbType.Integer) { Value = count });

            try
            {
                List<NodeWorkflowResult> result = [];

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add(new NodeWorkflowResult(
                        (Guid)npgsqlDataReader["id"],
                        npgsqlDataReader["name"] as string,
                        npgsqlDataReader["version"] as string,
                        (NodeWorkflowStatus)(short)npgsqlDataReader["status"],
                        (NodeJobReason)(short)npgsqlDataReader["reason"],
                        (NodeJobTarget)(short)npgsqlDataReader["target"],
                        npgsqlDataReader["node_id"] as Guid?,
                        (int)npgsqlDataReader["step_count"],
                        (int)npgsqlDataReader["ended_count"],
                        (int)npgsqlDataReader["failed_count"],
                        new DateTimeOffset((DateTime)npgsqlDataReader["created_at"]),
                        npgsqlDataReader["finished_at"] is DateTime finishedAt ? new DateTimeOffset(finishedAt) : null,
                        (NodeJobCreator)(short)npgsqlDataReader["created_by"],
                        DiGi.Node.PostgreSQL.Create.NodeJobPermission(npgsqlDataReader["permission"] as string),
                        (bool)npgsqlDataReader["trial"],
                        DiGi.Node.PostgreSQL.Create.NodeRunEstimate(npgsqlDataReader["estimate"] as string)));
                }

                return result;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}
