using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Reads which job of a workflow produced each of the given artifacts, and which machine computed it. A result taken from an earlier run keeps the machine of that run.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="sha256s">The artifacts.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>One entry for each artifact a finished job of the workflow produced, or null when they could not be read.</returns>
        public static async Task<List<NodeServerStepSourceResult>?> NodeServerStepSourceResultsAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, IEnumerable<string>? sha256s, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || sha256s is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT DISTINCT ON (o.sha256) o.sha256, j.id,
                    COALESCE(j.claimed_node_id, (
                        SELECT k.claimed_node_id FROM {Constants.TableName.Job} k
                        WHERE k.user_id = j.user_id AND k.memo_key = j.memo_key AND k.claimed_node_id IS NOT NULL AND k.status = {(int)NodeJobStatus.Succeeded}
                        ORDER BY k.finished_at DESC LIMIT 1)) AS node_id,
                    j.input::text AS input, j.input_artifacts, (p.manifest ->> 'SolverVersion')::int AS solver_version, w.owner_email
                FROM {Constants.TableName.Job} j
                JOIN {Constants.TableName.Workflow} w ON w.id = j.workflow_id
                JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                CROSS JOIN LATERAL unnest(j.output_artifacts) AS o(sha256)
                WHERE j.workflow_id = @workflow_id AND j.status = {(int)NodeJobStatus.Succeeded} AND o.sha256 = ANY (@sha256s)
                ORDER BY o.sha256, j.claimed_node_id IS NULL, j.finished_at DESC;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s.ToArray() });

            List<NodeServerStepSourceResult> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(new NodeServerStepSourceResult(
                    npgsqlDataReader.GetString(0),
                    npgsqlDataReader.GetGuid(1),
                    npgsqlDataReader["node_id"] is Guid nodeId ? nodeId : null,
                    npgsqlDataReader["input"] as string ?? "{}",
                    npgsqlDataReader["input_artifacts"] as string[] ?? [],
                    npgsqlDataReader["solver_version"] is int solverVersion ? solverVersion : null,
                    npgsqlDataReader["owner_email"] as string ?? string.Empty));
            }

            return result;
        }
    }
}
