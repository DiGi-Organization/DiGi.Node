using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Makes the jobs of a step whose producers all succeeded (18 §5.2–5.4): one for each batch of its map, or one for a step without a map. A job whose result an earlier run of the account made already is stored as finished with that result, unless the check of the server rejected a run with it.
        /// <para>Every limit is checked before anything is written, so a step that cannot run leaves no job. Call it inside a transaction that holds the lock of the account and the row of the workflow.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction.</param>
        /// <param name="nodeWorkflowRun">The run.</param>
        /// <param name="nodeWorkflowStep">The step.</param>
        /// <param name="nodePackage">The package of the step.</param>
        /// <param name="nodeWorkflowFiles">The files of the artifacts.</param>
        /// <param name="nodeSettingResults">The settings of the account.</param>
        /// <param name="func_PreferredNodeIds">Ranks the machines for the head start of a single job, or null for none.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs, or null for no minimum.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of new jobs, why the workflow must fail, or the collection to take apart first.</returns>
        public static async Task<NodeWorkflowExpandResult> ExpandNodeWorkflowStepAsync(
            this NpgsqlConnection npgsqlConnection,
            NodeWorkflowRun nodeWorkflowRun,
            NodeWorkflowStep nodeWorkflowStep,
            NodePackage nodePackage,
            NodeWorkflowFiles nodeWorkflowFiles,
            List<NodeSettingResult> nodeSettingResults,
            Func<PackageManifest?, NodeJobTarget, List<Guid>>? func_PreferredNodeIds,
            int? minimumWindowsBuild,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            int userId = nodeWorkflowRun.NodeUser.UserId;
            string stepId = nodeWorkflowStep.Id!;
            PackageManifest packageManifest = nodePackage.Manifest!;

            List<string> toolKeys = packageManifest.Tools ?? [];
            List<NodePackage> nodePackages_Tool = await npgsqlConnection.NodeSystemPackagesAsync(toolKeys, commandTimeout, cancellationToken) ?? [];
            if (nodePackage.DisabledAt is not null || nodePackages_Tool.Count != toolKeys.Count || nodePackages_Tool.Exists(x => x.DisabledAt is not null))
            {
                return new NodeWorkflowExpandResult(NodeJobReason.PackageDisabled);
            }

            // Where each input comes from.
            Dictionary<string, NodeWorkflowStepState> nodeWorkflowStepStates = await npgsqlConnection.NodeWorkflowStepStatesAsync(nodeWorkflowRun.Id, commandTimeout, cancellationToken) ?? [];
            ILookup<(string?, string?), string> lookup_Output = (await npgsqlConnection.NodeWorkflowOutputResultsAsync(nodeWorkflowRun.Id, nodeWorkflowStep.NodeWorkflowProducerIds(), commandTimeout: commandTimeout, cancellationToken: cancellationToken) ?? [])
                .ToLookup(x => (x.StepId, x.Name), x => x.Sha256!);

            List<string> Sha256s(NodeWorkflowBinding? nodeWorkflowBinding)
            {
                return nodeWorkflowBinding?.Kind == NodeWorkflowBindingKind.Parameter
                    ? DiGi.Node.Query.NodeWorkflowArtifactIds(nodeWorkflowRun.ParametersJson, nodeWorkflowBinding.Name) ?? []
                    : [.. lookup_Output[(nodeWorkflowBinding?.StepId, nodeWorkflowBinding?.Name)]];
            }

            List<string> sha256s_Over = nodeWorkflowStep.Map is NodeWorkflowMap nodeWorkflowMap ? Sha256s(DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowMap.Over)) : [];
            List<(string Name, NodeWorkflowBinding? Binding, List<string> Sha256s)> inputs = [];
            foreach (NodeWorkflowInput nodeWorkflowInput in nodeWorkflowStep.Inputs ?? [])
            {
                NodeWorkflowBinding? nodeWorkflowBinding = DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowInput.Binding);
                inputs.Add((nodeWorkflowInput.Name!, nodeWorkflowBinding, nodeWorkflowBinding?.Kind == NodeWorkflowBindingKind.Item ? [] : Sha256s(nodeWorkflowBinding)));
            }

            Dictionary<string, NodeArtifactItem> nodeArtifactItems = await npgsqlConnection.NodeArtifactItemsAsync(userId, sha256s_Over.Concat(inputs.SelectMany(x => x.Sha256s)), commandTimeout, cancellationToken) ?? [];
            if (!sha256s_Over.Concat(inputs.SelectMany(x => x.Sha256s)).All(nodeArtifactItems.ContainsKey))
            {
                return new NodeWorkflowExpandResult(NodeJobReason.ArtifactMissing);
            }

            // The elements of the map. Their number is known before a collection is opened, so a step that is too large costs nothing.
            bool isMap = nodeWorkflowStep.Map is not null;
            long elementCount = isMap ? sha256s_Over.Sum(x => (long)nodeArtifactItems[x].ElementCount) : 1;
            if (isMap && elementCount == 0)
            {
                if (nodeWorkflowStep.AllowEmpty != true)
                {
                    return new NodeWorkflowExpandResult(NodeJobReason.EmptyCollection);
                }

                await StepAsync(0, NodeWorkflowStepStatus.Succeeded);
                return new NodeWorkflowExpandResult(NodeJobReason.Undefined);
            }

            long jobCount = nodeWorkflowStep.NodeWorkflowJobCount(elementCount);
            if (jobCount > nodeSettingResults.First(x => x.Key == "workflows.maxJobsPerStep").Value)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: step {StepId} of workflow {WorkflowId} would make {JobCount} jobs", nameof(ExpandNodeWorkflowStepAsync), stepId, nodeWorkflowRun.Id, jobCount);
                return new NodeWorkflowExpandResult(NodeJobReason.FanOutLimitExceeded, refusedJobCount: jobCount);
            }

            List<NodeArtifactItem> nodeArtifactItems_Element = [];
            Dictionary<string, NodeWorkflowElement> dictionary_Element = new(StringComparer.Ordinal);
            foreach (string sha256 in sha256s_Over)
            {
                NodeArtifactItem nodeArtifactItem = nodeArtifactItems[sha256];
                if (nodeArtifactItem.ElementCount == 1)
                {
                    nodeArtifactItems_Element.Add(nodeArtifactItem);
                }
                else if (nodeArtifactItem.ElementCount > 1)
                {
                    if (!nodeWorkflowFiles.Elements.TryGetValue(sha256, out List<NodeWorkflowElement>? nodeWorkflowElements))
                    {
                        return new NodeWorkflowExpandResult(NodeJobReason.Undefined, 0, sha256);
                    }

                    if (nodeWorkflowElements?.Count != nodeArtifactItem.ElementCount)
                    {
                        return new NodeWorkflowExpandResult(NodeJobReason.ArtifactMissing);
                    }

                    foreach (NodeWorkflowElement nodeWorkflowElement in nodeWorkflowElements)
                    {
                        dictionary_Element.TryAdd(nodeWorkflowElement.Sha256, nodeWorkflowElement);
                        nodeArtifactItems_Element.Add(new NodeArtifactItem(nodeWorkflowElement.Sha256, NodeArtifactKind.Object, [nodeWorkflowElement.TypeName], 1, null, null));
                    }
                }
            }

            // The jobs.
            string parametersJson_Step = DiGi.Node.Query.NodeWorkflowStepParametersJson(nodeWorkflowStep.ParametersJson, nodeWorkflowRun.ParametersJson) ?? "{}";
            int batchSize = Math.Max(1, nodeWorkflowStep.Map?.BatchSize ?? 1);
            bool isDeterministic = packageManifest.Execution?.Deterministic == true;
            List<(Guid Id, string InputJson, string? MemoKey, string[] Sha256s, int? ElementIndex, int ElementCount)> jobs = [];
            for (int i = 0; i < jobCount; i++)
            {
                List<NodeArtifactItem> nodeArtifactItems_Batch = isMap ? nodeArtifactItems_Element.GetRange(i * batchSize, Math.Min(batchSize, nodeArtifactItems_Element.Count - (i * batchSize))) : [];

                bool isComplete = true;
                List<NodeStepRequestInput> nodeStepRequestInputs = [];
                Dictionary<string, IReadOnlyList<string>> dictionary_Input = new(StringComparer.Ordinal);
                foreach ((string name, NodeWorkflowBinding? nodeWorkflowBinding, List<string> sha256s) in inputs)
                {
                    List<NodeArtifactItem> nodeArtifactItems_Input = nodeWorkflowBinding?.Kind == NodeWorkflowBindingKind.Item ? nodeArtifactItems_Batch : [.. sha256s.Select(x => nodeArtifactItems[x])];
                    int actualCount = (int)Math.Min(int.MaxValue, nodeArtifactItems_Input.Sum(x => (long)x.ElementCount));
                    int expectedCount = actualCount;

                    // What a mapped step gave is counted in the elements of its map, because an element may give any number of outputs.
                    if (nodeWorkflowBinding?.Kind == NodeWorkflowBindingKind.AllStepOutputs && nodeWorkflowStepStates.TryGetValue(nodeWorkflowBinding.StepId!, out NodeWorkflowStepState? nodeWorkflowStepState))
                    {
                        expectedCount = nodeWorkflowStepState.TotalCount ?? 0;
                        actualCount = nodeWorkflowStepState.SucceededCount;
                        isComplete &= expectedCount == actualCount;
                    }

                    NodeArtifactKind nodeArtifactKind = packageManifest.Inputs?.Find(x => x.Name == name)?.Kind ?? NodeArtifactKind.Undefined;
                    bool isFile = nodeArtifactKind == NodeArtifactKind.File;
                    List<string> sha256s_Input = [.. nodeArtifactItems_Input.Select(x => x.Sha256)];
                    nodeStepRequestInputs.Add(new NodeStepRequestInput(name, nodeArtifactKind, expectedCount, actualCount, sha256s_Input, isFile ? nodeArtifactItems_Input.Select(x => x.FileName ?? string.Empty) : null, isFile ? nodeArtifactItems_Input.Select(x => x.MediaType ?? string.Empty) : null));
                    dictionary_Input[name] = sha256s_Input;
                }

                // The key does not know how many elements are missing, and a step can see it, so such a job always runs.
                string? memoKey = isDeterministic && isComplete ? DiGi.Node.Query.NodeMemoKey(nodePackage.Sha256, nodePackages_Tool.Select(x => x.Sha256!), parametersJson_Step, dictionary_Input) : null;

                jobs.Add((Guid.NewGuid(), new NodeStepRequest(parametersJson_Step, nodeStepRequestInputs).ToJsonObject()!.ToJsonString(), memoKey, [.. dictionary_Input.Values.SelectMany(x => x).Distinct(StringComparer.Ordinal)], isMap ? i * batchSize : null, isMap ? nodeArtifactItems_Batch.Count : 1));
            }

            // Results of earlier runs. When the check of the server rejected a run, no result it had is taken over: also not the one a copy in it came from, nor those of its other machines, because only a sample was checked.
            // Their references are renewed below, in the same transaction, so nothing deletes them in between.
            Dictionary<string, (Guid Id, string[] Sha256s)> dictionary_Memo = new(StringComparer.Ordinal);
            string[] memoKeys = [.. jobs.Select(x => x.MemoKey).OfType<string>().Distinct(StringComparer.Ordinal)];
            if (memoKeys.Length > 0)
            {
                string commandText_Memo = $@"
                    SELECT DISTINCT ON (j.memo_key) j.memo_key, j.id, j.output_artifacts
                    FROM {Constants.TableName.Job} j
                    WHERE j.user_id = @user_id AND j.memo_key = ANY (@memo_keys) AND j.status = 10 AND j.outputs IS NOT NULL
                      AND NOT EXISTS (
                        SELECT 1 FROM unnest(j.output_artifacts) AS o(sha256)
                        WHERE NOT EXISTS (SELECT 1 FROM {Constants.TableName.ArtifactReference} r WHERE r.owner_user_id = @user_id AND r.sha256 = o.sha256))
                      AND NOT EXISTS (
                        SELECT 1 FROM {Constants.TableName.Job} k JOIN {Constants.TableName.Workflow} w ON w.id = k.workflow_id
                        WHERE k.user_id = @user_id AND k.memo_key = j.memo_key AND k.status = 10
                          AND w.reason = {(int)NodeJobReason.ResultMismatch} AND w.finished_at >= COALESCE(j.reused_at, j.finished_at))
                    ORDER BY j.memo_key, j.finished_at DESC;";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Memo, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memo_keys", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = memoKeys });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    string[] sha256s = npgsqlDataReader["output_artifacts"] as string[] ?? [];
                    if (sha256s.All(nodeWorkflowFiles.Exists))
                    {
                        dictionary_Memo[npgsqlDataReader.GetString(0)] = (npgsqlDataReader.GetGuid(1), sha256s);
                    }
                }
            }

            Guid?[] memoJobIds = [.. jobs.Select(x => x.MemoKey is not null && dictionary_Memo.TryGetValue(x.MemoKey, out (Guid Id, string[] Sha256s) memo) ? memo.Id : (Guid?)null)];
            int jobCount_New = memoJobIds.Count(x => x is null);

            // A step whose size was known at the start has its storage reserved already.
            if (nodeWorkflowStep.NodeWorkflowElementCount(nodeWorkflowRun.ParametersJson, nodeArtifactItems) is null)
            {
                long neededBytes = (jobCount_New * (packageManifest.Limits?.OutputMiB ?? 0) * 1024L * 1024L) + dictionary_Element.Values.Sum(x => x.StoredBytes);
                NodeArtifactUsage? nodeArtifactUsage = await npgsqlConnection.NodeArtifactUsageAsync(userId, commandTimeout, cancellationToken);
                if (nodeArtifactUsage is null || nodeArtifactUsage.ReferenceBytes + nodeArtifactUsage.UploadBytes + nodeArtifactUsage.ReservedBytes + neededBytes > nodeSettingResults.First(x => x.Key == "artifacts.quotaGB").Value * DiGi.Node.Constants.Limit.GigabyteBytes)
                {
                    return new NodeWorkflowExpandResult(NodeJobReason.QuotaExceeded);
                }
            }

            await ElementsAsync([.. dictionary_Element.Values.OrderBy(x => x.Sha256, StringComparer.Ordinal)]);

            string commandText = $@"
                INSERT INTO {Constants.TableName.Job} (id, user_id, email, package_id, target, node_id, created_by, access_token_id, permission, allowed_node_ids, input, status,
                    workflow_id, step_id, memo_key, input_artifacts, output_artifacts, outputs, element_index, element_count, reused_at, result, finished_at, map_rows)
                SELECT n.id, w.owner_user_id, w.owner_email, @package_id, w.target, w.node_id, w.created_by, w.access_token_id, w.permission, w.allowed_node_ids, n.input::jsonb, CASE WHEN o.id IS NULL THEN 1 ELSE 10 END,
                    w.id, @step_id, n.memo_key, n.input_artifacts::text[], o.output_artifacts, o.outputs, n.element_index, n.element_count, COALESCE(o.reused_at, o.finished_at), o.result, CASE WHEN o.id IS NULL THEN NULL ELSE now() END, o.map_rows
                FROM {Constants.TableName.Workflow} w
                CROSS JOIN unnest(@ids, @inputs, @memo_keys, @input_artifacts, @element_indexes, @element_counts, @memo_job_ids) AS n(id, input, memo_key, input_artifacts, element_index, element_count, memo_job_id)
                LEFT JOIN {Constants.TableName.Job} o ON o.id = n.memo_job_id
                WHERE w.id = @workflow_id;

                UPDATE {Constants.TableName.ArtifactReference} SET expires_at = NULL WHERE owner_user_id = @user_id AND sha256 = ANY (@sha256s);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = nodeWorkflowRun.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_id", NpgsqlDbType.Text) { Value = stepId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_id", NpgsqlDbType.Uuid) { Value = nodePackage.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = jobs.Select(x => x.Id).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("inputs", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = jobs.Select(x => x.InputJson).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memo_keys", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = jobs.Select(x => x.MemoKey).ToArray() });

                // An array of arrays would need rows of one length; the ids are hexadecimal, so the text form is safe.
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("input_artifacts", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = jobs.Select(x => "{" + string.Join(",", x.Sha256s) + "}").ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("element_indexes", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = jobs.Select(x => x.ElementIndex).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("element_counts", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = jobs.Select(x => x.ElementCount).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memo_job_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = memoJobIds });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = jobs.SelectMany(x => x.Sha256s).Concat(dictionary_Memo.Values.SelectMany(x => x.Sha256s)).Distinct(StringComparer.Ordinal).ToArray() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await StepAsync((int)elementCount, NodeWorkflowStepStatus.Running);

            // Several jobs go to several machines anyway, so only a single one has a head start (04 §3.4).
            bool hasHeadStart = jobs.Count == 1 && jobCount_New == 1 && nodeWorkflowRun.Target != NodeJobTarget.Node
                && await npgsqlConnection.SetNodeJobPreferredNodeAsync(jobs[0].Id, func_PreferredNodeIds?.Invoke(packageManifest, nodeWorkflowRun.Target), minimumWindowsBuild, commandTimeout, cancellationToken) is not null;

            return new NodeWorkflowExpandResult(NodeJobReason.Undefined, jobCount_New, null, hasHeadStart);

            async Task StepAsync(int totalCount, NodeWorkflowStepStatus nodeWorkflowStepStatus)
            {
                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.WorkflowStep} SET status = @status, total_count = @total_count WHERE workflow_id = @workflow_id AND step_id = @step_id;", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = nodeWorkflowRun.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_id", NpgsqlDbType.Text) { Value = stepId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)nodeWorkflowStepStatus });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("total_count", NpgsqlDbType.Integer) { Value = totalCount });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            async Task ElementsAsync(List<NodeWorkflowElement> nodeWorkflowElements)
            {
                if (nodeWorkflowElements.Count == 0)
                {
                    return;
                }

                // The same locks as the commit of an upload, in one order for everybody. They are taken by the first two digits, so a large collection needs at most 256.
                foreach (string prefix in nodeWorkflowElements.Select(x => x.Sha256[..2]).Distinct(StringComparer.Ordinal))
                {
                    await using NpgsqlCommand npgsqlCommand_Lock = new("SELECT pg_advisory_xact_lock(hashtext(@artifact), hashtext(@prefix));", npgsqlConnection);
                    npgsqlCommand_Lock.CommandTimeout = commandTimeout;
                    npgsqlCommand_Lock.Parameters.Add(new NpgsqlParameter("artifact", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Artifact });
                    npgsqlCommand_Lock.Parameters.Add(new NpgsqlParameter("prefix", NpgsqlDbType.Text) { Value = prefix });
                    await npgsqlCommand_Lock.ExecuteNonQueryAsync(cancellationToken);
                }

                string[] sha256s = [.. nodeWorkflowElements.Select(x => x.Sha256)];
                HashSet<string> sha256s_Existing = new(StringComparer.Ordinal);
                await using (NpgsqlCommand npgsqlCommand_Existing = new($"SELECT sha256 FROM {Constants.TableName.Artifact} WHERE sha256 = ANY (@sha256s);", npgsqlConnection))
                {
                    npgsqlCommand_Existing.CommandTimeout = commandTimeout;
                    npgsqlCommand_Existing.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s });
                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand_Existing.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        sha256s_Existing.Add(npgsqlDataReader.GetString(0));
                    }
                }

                // The files first, as at the commit of an upload.
                List<NodeWorkflowElement> nodeWorkflowElements_Placed = nodeWorkflowElements.FindAll(x => nodeWorkflowFiles.Place(x, sha256s_Existing.Contains(x.Sha256)));

                string commandText_Artifact = $@"
                    INSERT INTO {Constants.TableName.Artifact} (sha256, kind, type_names, element_count, stored_sha256, stored_bytes, content_bytes)
                    SELECT e.sha256, {(int)NodeArtifactKind.Object}, ARRAY[e.type_name], 1, e.stored_sha256, e.stored_bytes, e.content_bytes
                    FROM unnest(@placed, @type_names, @stored_sha256s, @stored_bytes, @content_bytes) AS e(sha256, type_name, stored_sha256, stored_bytes, content_bytes)
                    ON CONFLICT (sha256) DO UPDATE SET stored_sha256 = excluded.stored_sha256, stored_bytes = excluded.stored_bytes;

                    INSERT INTO {Constants.TableName.ArtifactReference} AS r (owner_user_id, sha256, workflow_id, role)
                    SELECT @user_id, unnest(@sha256s), @workflow_id, {(int)NodeArtifactRole.Intermediate}
                    ON CONFLICT (owner_user_id, sha256) DO UPDATE SET
                        workflow_id = CASE WHEN r.expires_at <= now() AND NOT r.pinned THEN excluded.workflow_id ELSE COALESCE(r.workflow_id, excluded.workflow_id) END,
                        role = CASE WHEN r.expires_at <= now() AND NOT r.pinned THEN excluded.role ELSE r.role END,
                        expires_at = NULL;";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Artifact, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = nodeWorkflowRun.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("placed", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = nodeWorkflowElements_Placed.Select(x => x.Sha256).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("type_names", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = nodeWorkflowElements_Placed.Select(x => x.TypeName).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("stored_sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = nodeWorkflowElements_Placed.Select(x => x.StoredSha256).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("stored_bytes", NpgsqlDbType.Array | NpgsqlDbType.Bigint) { Value = nodeWorkflowElements_Placed.Select(x => x.StoredBytes).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("content_bytes", NpgsqlDbType.Array | NpgsqlDbType.Bigint) { Value = nodeWorkflowElements_Placed.Select(x => x.ContentBytes).ToArray() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
        }
    }
}
