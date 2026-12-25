using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the row of a workflow and locks it until the transaction ends. The packages of its steps are not read.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The run, or null when there is none; its status, why it ended and when it was started.</returns>
        public static async Task<(NodeWorkflowRun? NodeWorkflowRun, NodeWorkflowStatus Status, NodeJobReason Reason, TimeSpan Age)> NodeWorkflowRunForUpdateAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return default;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT *, now() - created_at AS age FROM {Constants.TableName.Workflow} WHERE id = @id FOR UPDATE;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            if (!await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                return default;
            }

            NodeWorkflowRun nodeWorkflowRun = new(
                workflowId,
                new NodeUser((int)npgsqlDataReader["owner_user_id"], (string)npgsqlDataReader["owner_email"]),
                npgsqlDataReader["request_id"] as Guid?,
                new NodeWorkflow(JsonNode.Parse((string)npgsqlDataReader["definition"]) as JsonObject),
                (string)npgsqlDataReader["definition_hash"],
                npgsqlDataReader["parameters"] as string ?? "{}",
                (NodeJobTarget)(short)npgsqlDataReader["target"],
                npgsqlDataReader["node_id"] as Guid?,
                (NodeJobCreator)(short)npgsqlDataReader["created_by"],
                isTrial: (bool)npgsqlDataReader["trial"]);

            return (nodeWorkflowRun, (NodeWorkflowStatus)(short)npgsqlDataReader["status"], (NodeJobReason)(short)npgsqlDataReader["reason"], (TimeSpan)npgsqlDataReader["age"]);
        }
    }
}
