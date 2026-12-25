using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the finished jobs of a caller's workflow maps with a number above the given one, numbered before by <see cref="Modify.SetNodeJobMapSerialsAsync"/>.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account of the caller.</param>
        /// <param name="after">The number of the last answer; 0 for the first one.</param>
        /// <param name="count">The largest number of jobs to answer.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs and what holds for the workflow, or null for a workflow that is not the caller's.</returns>
        public static async Task<NodeMapJobs?> NodeMapJobsAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int userId, long after, int count, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            // A batch is rejected when the check of the server ended the workflow. It passed one when a step reports on it, unless that step could not check at all.
            string commandText_Workflow = $@"
                SELECT w.reason = {(int)NodeJobReason.ResultMismatch},
                    EXISTS (SELECT 1 FROM {Constants.TableName.WorkflowStep} s WHERE s.workflow_id = w.id AND s.report IS NOT NULL AND (s.report ->> 'KeptPrivateReason') IS DISTINCT FROM 'SolverVersion')
                FROM {Constants.TableName.Workflow} w
                WHERE w.id = @workflow_id AND w.owner_user_id = @user_id;";

            NodeMapCheck nodeMapCheck;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Workflow, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                nodeMapCheck = npgsqlDataReader.GetBoolean(0) ? NodeMapCheck.Rejected : npgsqlDataReader.GetBoolean(1) ? NodeMapCheck.Accepted : NodeMapCheck.NotChecked;
            }

            // Read from the packages of the steps, so the values are known before the first job of a step is made.
            string commandText_Values = $@"
                SELECT p.manifest::text
                FROM {Constants.TableName.WorkflowStep} s JOIN {Constants.TableName.Package} p ON p.sha256 = s.package_hash
                WHERE s.workflow_id = @workflow_id AND (p.manifest ->> 'Map') IS NOT NULL
                ORDER BY s.step_id;";

            List<PackageMapValue> packageMapValues = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Values, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    List<PackageMapValue> packageMapValues_Step = new PackageManifest(JsonNode.Parse(npgsqlDataReader.GetString(0)) as JsonObject).Map?.Values ?? [];
                    packageMapValues.AddRange(packageMapValues_Step.Where(x => !packageMapValues.Exists(y => y.Column == x.Column)));
                }
            }

            string commandText_Jobs = $@"
                SELECT j.id, j.status, j.map_serial, p.manifest::text, j.outputs::text, ARRAY(SELECT a.sha256 FROM {Constants.TableName.Artifact} a WHERE a.sha256 = ANY (j.input_artifacts) AND a.kind = {(int)NodeArtifactKind.Object} ORDER BY a.sha256)
                FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                WHERE j.workflow_id = @workflow_id AND j.map_serial > @after
                ORDER BY j.map_serial
                LIMIT @count;";

            List<NodeMapJob> nodeMapJobs = [];
            long after_Next = after;
            bool hasMore = false;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Jobs, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("after", NpgsqlDbType.Bigint) { Value = after });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("count", NpgsqlDbType.Integer) { Value = count + 1 });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    if (nodeMapJobs.Count == count)
                    {
                        hasMore = true;
                        break;
                    }

                    after_Next = npgsqlDataReader.GetInt64(2);
                    if (new PackageManifest(JsonNode.Parse(npgsqlDataReader.GetString(3)) as JsonObject).Map is not PackageMap packageMap)
                    {
                        continue;
                    }

                    NodeJobStatus nodeJobStatus = (NodeJobStatus)npgsqlDataReader.GetInt16(1);
                    string? sha256 = null;
                    if (nodeJobStatus == NodeJobStatus.Succeeded && !npgsqlDataReader.IsDBNull(4) && packageMap.Output is string name && JsonNode.Parse(npgsqlDataReader.GetString(4)) is JsonObject jsonObject && jsonObject[name] is JsonArray { Count: 1 } jsonArray)
                    {
                        sha256 = jsonArray[0]?.GetValue<string>();
                    }

                    nodeMapJobs.Add(new NodeMapJob(npgsqlDataReader.GetGuid(0), nodeJobStatus, new NodeJobMap(workflowId, packageMap, sha256, npgsqlDataReader.GetFieldValue<string[]>(5))));
                }
            }

            return new NodeMapJobs(packageMapValues, nodeMapCheck, nodeMapJobs, after_Next, hasMore);
        }
    }
}
