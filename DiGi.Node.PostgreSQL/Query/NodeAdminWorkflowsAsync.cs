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
        /// Reads the workflows of every account for the operator, newest first (04, operator routes, D92). No parameter, input or output is read.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeWorkflowStatus">Only workflows in this status, or null for any.</param>
        /// <param name="nodeId">Only workflows that name this machine or have a job it claimed, or null for any.</param>
        /// <param name="count">The largest number of workflows to return.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflows; an empty list when there is none or a table is missing, or null without a connection.</returns>
        public static async Task<List<NodeAdminWorkflow>?> NodeAdminWorkflowsAsync(this NpgsqlConnection? npgsqlConnection, NodeWorkflowStatus? nodeWorkflowStatus = null, Guid? nodeId = null, int count = 100, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT w.id, w.owner_user_id, w.owner_email, w.definition ->> 'Name' AS name, w.definition ->> 'Version' AS version, w.status, w.reason, w.node_id, w.created_at, w.finished_at,
                    COALESCE(n.display_name, n.machine_name) AS machine_name
                FROM {Constants.TableName.Workflow} w
                LEFT JOIN {Constants.TableName.Node} n ON n.id = w.node_id
                WHERE (@status IS NULL OR w.status = @status)
                    AND (@node_id IS NULL OR w.node_id = @node_id OR EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.workflow_id = w.id AND j.claimed_node_id = @node_id))
                ORDER BY w.created_at DESC, w.id
                LIMIT @count;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = nodeWorkflowStatus is null ? DBNull.Value : (short)nodeWorkflowStatus });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("count", NpgsqlDbType.Integer) { Value = count });

            try
            {
                List<NodeAdminWorkflow> result = [];

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add(new NodeAdminWorkflow(
                        (Guid)npgsqlDataReader["id"],
                        (int)npgsqlDataReader["owner_user_id"],
                        npgsqlDataReader["owner_email"] as string,
                        npgsqlDataReader["name"] as string,
                        npgsqlDataReader["version"] as string,
                        npgsqlDataReader["node_id"] as Guid?,
                        npgsqlDataReader["machine_name"] as string,
                        (NodeWorkflowStatus)(short)npgsqlDataReader["status"],
                        (NodeJobReason)(short)npgsqlDataReader["reason"],
                        new DateTimeOffset((DateTime)npgsqlDataReader["created_at"]),
                        npgsqlDataReader["finished_at"] is DateTime finishedAt ? new DateTimeOffset(finishedAt) : null));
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
