using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the running workflows that have jobs left of which none is on a machine now (17 §3.5). The caller decides whether a machine could start one.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflows, or null without a connection.</returns>
        public static async Task<List<NodeWaitingWorkflowResult>?> NodeWaitingWorkflowResultsAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            // An interrupted job (5) waits for its own machine, so only the queued ones (1) name a script that another machine could take.
            string commandText = $@"
                SELECT w.id, w.owner_user_id, w.target, w.node_id, w.allowed_node_ids,
                    COALESCE(array_agg(DISTINCT j.package_id) FILTER (WHERE j.status = {(int)NodeJobStatus.Queued}), ARRAY[]::uuid[])
                FROM {Constants.TableName.Workflow} w
                JOIN {Constants.TableName.Job} j ON j.workflow_id = w.id AND j.status < 10
                WHERE w.status = {(int)NodeWorkflowStatus.Running}
                GROUP BY w.id
                HAVING bool_and(j.status IN ({(int)NodeJobStatus.Queued}, {(int)NodeJobStatus.Interrupted}))
                ORDER BY w.created_at;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            List<NodeWaitingWorkflowResult> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(new NodeWaitingWorkflowResult(
                    npgsqlDataReader.GetGuid(0),
                    npgsqlDataReader.GetInt32(1),
                    [.. npgsqlDataReader.GetFieldValue<Guid[]>(5)],
                    (NodeJobTarget)npgsqlDataReader.GetInt16(2),
                    npgsqlDataReader.IsDBNull(3) ? null : npgsqlDataReader.GetGuid(3),
                    npgsqlDataReader.IsDBNull(4) ? null : [.. npgsqlDataReader.GetFieldValue<Guid[]>(4)]));
            }

            return result;
        }
    }
}
