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
        /// Closes the decisions about requests of AI models that no longer wait (17 §2), whatever ended them: the answer of the user, the time, a cancel or the operator. From then on they are not pinned, not mailed and are deleted with the other events (05 §5).
        /// <para>The answer of the user calls it in its own transaction, so the bell is right at once; the sweep of each minute does the rest.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userIds">Only these accounts, or null for all.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of decisions closed, or -1 without a connection.</returns>
        public static async Task<int> ResolveNodeDecisionsAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<int>? userIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Event} e SET resolved_at = now()
                WHERE e.severity = {(int)NodeEventSeverity.Decision} AND e.resolved_at IS NULL AND e.type = {(int)NodeEventType.ApprovalRequested}
                  AND (@user_ids IS NULL OR e.recipient_user_id = ANY (@user_ids))
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.id = e.job_id AND j.status = {(int)NodeJobStatus.AwaitingApproval})
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Workflow} w WHERE w.id = e.workflow_id AND w.status = {(int)NodeWorkflowStatus.AwaitingApproval});";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = (object?)userIds?.ToArray() ?? DBNull.Value });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
