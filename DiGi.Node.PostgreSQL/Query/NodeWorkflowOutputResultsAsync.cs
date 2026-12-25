using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the outputs of the succeeded jobs of some steps: for each step in the order of the elements, and for each output in the order the machine uploaded it.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="stepIds">The steps.</param>
        /// <param name="count">The largest number to read, or null for all.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The outputs, or null without a connection.</returns>
        public static async Task<List<NodeWorkflowOutputResult>?> NodeWorkflowOutputResultsAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, IEnumerable<string>? stepIds, int? count = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT j.step_id, o.key AS name, s.sha256, r.file_name, r.media_type, r.pinned, r.expires_at
                FROM (
                    SELECT step_id, user_id, element_index, id, outputs FROM {Constants.TableName.Job}
                    WHERE workflow_id = @workflow_id AND step_id = ANY (@step_ids) AND status = 10
                    UNION ALL
                    SELECT p.step_id, w.owner_user_id, NULL, NULL, p.outputs FROM {Constants.TableName.WorkflowStep} p JOIN {Constants.TableName.Workflow} w ON w.id = p.workflow_id
                    WHERE p.workflow_id = @workflow_id AND p.step_id = ANY (@step_ids) AND p.outputs IS NOT NULL) j
                CROSS JOIN LATERAL jsonb_each(j.outputs) o
                CROSS JOIN LATERAL jsonb_array_elements_text(o.value) WITH ORDINALITY s(sha256, number)
                LEFT JOIN {Constants.TableName.ArtifactReference} r ON r.owner_user_id = j.user_id AND r.sha256 = s.sha256
                ORDER BY array_position(@step_ids, j.step_id), j.element_index NULLS FIRST, j.id, o.key, s.number
                LIMIT @count;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_ids", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = (stepIds ?? []).ToArray() });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("count", NpgsqlDbType.Integer) { Value = (object?)count ?? DBNull.Value });

            List<NodeWorkflowOutputResult> result = [];

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(new NodeWorkflowOutputResult((string)npgsqlDataReader["step_id"], (string)npgsqlDataReader["name"], (string)npgsqlDataReader["sha256"], npgsqlDataReader["file_name"] as string, npgsqlDataReader["media_type"] as string, npgsqlDataReader["pinned"] as bool?, npgsqlDataReader["expires_at"] is DateTime expiresAt ? new DateTimeOffset(expiresAt) : null));
            }

            return result;
        }
    }
}
