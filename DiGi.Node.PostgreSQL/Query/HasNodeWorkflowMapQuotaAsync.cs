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
        /// Tells whether the account can still store what the steps that map over an output will reserve, before the elements of that output are made (18 §4.3).
        /// <para>It refuses only what <see cref="Modify.ExpandNodeWorkflowStepAsync"/> would refuse too: every result of the same package that the account has may be taken over and needs no space, so all of them are subtracted. That method decides in the end.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="binding">The output, as a map names it: <c>step.output</c>.</param>
        /// <param name="elementCount">The number of elements the output will have.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>False when it does not fit; true when it does or when nothing maps over the output; null when it could not be read.</returns>
        public static async Task<bool?> HasNodeWorkflowMapQuotaAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, string? binding, long elementCount, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(binding))
            {
                return null;
            }

            int userId = 0;
            NodeWorkflow? nodeWorkflow = null;
            Dictionary<string, (PackageManifest PackageManifest, long ResultCount)> packages = new(StringComparer.Ordinal);
            string commandText = $@"
                SELECT w.owner_user_id, w.definition::text AS definition, s.step_id, p.manifest::text AS manifest,
                    (SELECT count(DISTINCT j.memo_key) FROM {Constants.TableName.Job} j
                     WHERE j.user_id = w.owner_user_id AND j.package_id = p.id AND j.memo_key IS NOT NULL AND j.status = {(int)NodeJobStatus.Succeeded}) AS result_count
                FROM {Constants.TableName.Workflow} w
                JOIN {Constants.TableName.WorkflowStep} s ON s.workflow_id = w.id
                JOIN {Constants.TableName.Package} p ON p.sha256 = s.package_hash
                WHERE w.id = @workflow_id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    userId = npgsqlDataReader.GetInt32(0);
                    nodeWorkflow ??= new NodeWorkflow(JsonNode.Parse(npgsqlDataReader.GetString(1)) as JsonObject);
                    packages[npgsqlDataReader.GetString(2)] = (new PackageManifest(JsonNode.Parse(npgsqlDataReader.GetString(3)) as JsonObject), npgsqlDataReader.GetInt64(4));
                }
            }

            long neededBytes = 0;
            foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflow?.Steps ?? [])
            {
                if (nodeWorkflowStep.Map?.Over == binding && nodeWorkflowStep.Id is string id && packages.TryGetValue(id, out (PackageManifest PackageManifest, long ResultCount) package))
                {
                    neededBytes += Math.Max(0, nodeWorkflowStep.NodeWorkflowJobCount(elementCount) - package.ResultCount) * (package.PackageManifest.Limits?.OutputMiB ?? 0) * 1024L * 1024L;
                }
            }

            if (neededBytes == 0)
            {
                return true;
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            NodeArtifactUsage? nodeArtifactUsage = await npgsqlConnection.NodeArtifactUsageAsync(userId, commandTimeout, cancellationToken);
            if (nodeArtifactUsage is null || nodeSettingResults?.FirstOrDefault(x => x.Key == "artifacts.quotaGB") is not NodeSettingResult nodeSettingResult)
            {
                return null;
            }

            return nodeArtifactUsage.ReferenceBytes + nodeArtifactUsage.UploadBytes + nodeArtifactUsage.ReservedBytes + neededBytes <= nodeSettingResult.Value * DiGi.Node.Constants.Limit.GigabyteBytes;
        }
    }
}
