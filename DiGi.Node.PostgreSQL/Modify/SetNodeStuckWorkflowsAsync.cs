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
        /// Stores which running workflows cannot go on now, and tells the owner of each that has been so for ten minutes (17 §3.5): once, and again only after a machine took one of its jobs in between.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowIds">Every workflow that cannot go on now. The time of all others starts anew.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection.</returns>
        public static async Task<int> SetNodeStuckWorkflowsAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<Guid>? workflowIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return -1;
            }

            // The last time a machine took a job of the workflow: that is when it moved.
            string moved = $"(SELECT max(c.claimed_at) FROM {Constants.TableName.JobClaim} c JOIN {Constants.TableName.Job} j ON j.id = c.job_id WHERE j.workflow_id = w.id)";
            string commandText = $@"
                UPDATE {Constants.TableName.Workflow} SET stuck_since = NULL WHERE status < 10 AND stuck_since IS NOT NULL AND id <> ALL (@ids);

                UPDATE {Constants.TableName.Workflow} w SET stuck_since = now()
                WHERE w.id = ANY (@ids) AND w.status = {(int)NodeWorkflowStatus.Running} AND (w.stuck_since IS NULL OR w.stuck_since < {moved});

                SELECT w.id FROM {Constants.TableName.Workflow} w
                WHERE w.id = ANY (@ids) AND w.status = {(int)NodeWorkflowStatus.Running} AND w.stuck_since <= now() - @duration
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Event} e WHERE e.workflow_id = w.id AND e.type = {(int)NodeEventType.WorkflowStuck} AND e.created_at > COALESCE({moved}, w.created_at));";

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            List<Guid> ids = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = workflowIds?.ToArray() ?? [] });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("duration", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.WorkflowStuck });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    ids.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            int result = await npgsqlConnection.InsertNodeWorkflowEventAsync(ids, NodeEventType.WorkflowStuck, NodeEventSeverity.Warning, NodeEventActor.System, null, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return result;
        }
    }
}
