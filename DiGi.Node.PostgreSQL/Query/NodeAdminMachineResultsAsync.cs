using DiGi.Node.Classes;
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
        /// Reads every machine that was not removed, with its owners, the jobs it holds and the evidence of its dispute mark, for the operator (04, operator routes, D92). The jobs are read without their input, result, progress text and error message.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machines, the oldest first; an empty list when there is none or a table is missing, or null without a connection.</returns>
        public static async Task<List<NodeAdminMachineResult>?> NodeAdminMachineResultsAsync(this NpgsqlConnection? npgsqlConnection, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            try
            {
                // The evidence is read through the whole row, so a database that no write has upgraded yet answers without it instead of failing on the column.
                string commandText = $@"
                    SELECT n.*, to_jsonb(n) ->> 'disputed_evidence' AS dispute_evidence
                    FROM {Constants.TableName.Node} n
                    WHERE n.revoked_at IS NULL
                    ORDER BY n.created_at, n.id;";

                List<(DiGi.Node.Classes.Node Node, Guid? DisputedJobId, string? DisputeEvidenceJson)> rows = [];

                await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        DiGi.Node.Classes.Node? node = npgsqlDataReader.Node();
                        if (node is not null)
                        {
                            rows.Add((node, npgsqlDataReader["disputed_job_id"] as Guid?, npgsqlDataReader["dispute_evidence"] as string));
                        }
                    }
                }

                Dictionary<Guid, List<NodeUser>> owners_ByNode = [];
                Dictionary<Guid, List<DiGi.Node.Classes.NodeJob>> nodeJobs_ByNode = [];

                string status_Held = string.Join(", ", (int)NodeJobStatus.Claimed, (int)NodeJobStatus.Running, (int)NodeJobStatus.CancelRequested, (int)NodeJobStatus.Interrupted);

                foreach (Guid[] nodeIds in rows.Select(x => x.Node.Id).Chunk(1000))
                {
                    await using (NpgsqlCommand npgsqlCommand = new($"SELECT node_id, user_id, email FROM {Constants.TableName.NodeAccess} WHERE node_id = ANY (@node_ids) AND role = {(int)NodeAccessRole.Owner} AND accepted_at IS NOT NULL AND revoked_at IS NULL ORDER BY accepted_at, user_id;", npgsqlConnection))
                    {
                        npgsqlCommand.CommandTimeout = commandTimeout;
                        npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeIds });

                        await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                        while (await npgsqlDataReader.ReadAsync(cancellationToken))
                        {
                            Guid nodeId = (Guid)npgsqlDataReader["node_id"];
                            if (!owners_ByNode.TryGetValue(nodeId, out List<NodeUser>? owners))
                            {
                                owners = [];
                                owners_ByNode[nodeId] = owners;
                            }

                            owners.Add(new NodeUser((int)npgsqlDataReader["user_id"], npgsqlDataReader["email"] as string));
                        }
                    }

                    await using (NpgsqlCommand npgsqlCommand = new($"SELECT id, user_id, email, package_id, target, node_id, request_id, claimed_node_id, claim_id, NULL::text AS input, memory_limit_mib, status, reason, progress_current, progress_total, NULL::text AS progress_message, attempts, NULL::text AS checkpoint, checkpoint_seq, NULL::text AS result, error_type, NULL::text AS error_message, claimed_at, interrupted_at, created_at, started_at, finished_at, finished_late, created_by, permission, estimate, now() AS now FROM {Constants.TableName.Job} WHERE claimed_node_id = ANY (@node_ids) AND status IN ({status_Held});", npgsqlConnection))
                    {
                        npgsqlCommand.CommandTimeout = commandTimeout;
                        npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeIds });

                        await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                        while (await npgsqlDataReader.ReadAsync(cancellationToken))
                        {
                            DiGi.Node.Classes.NodeJob? nodeJob = npgsqlDataReader.NodeJob(new DateTimeOffset((DateTime)npgsqlDataReader["now"]), graceEndsAt);
                            if (nodeJob?.ClaimedNodeId is not Guid nodeId)
                            {
                                continue;
                            }

                            if (!nodeJobs_ByNode.TryGetValue(nodeId, out List<DiGi.Node.Classes.NodeJob>? nodeJobs))
                            {
                                nodeJobs = [];
                                nodeJobs_ByNode[nodeId] = nodeJobs;
                            }

                            nodeJobs.Add(nodeJob);
                        }
                    }
                }

                List<NodeAdminMachineResult> result = [];
                foreach ((DiGi.Node.Classes.Node Node, Guid? DisputedJobId, string? DisputeEvidenceJson) row in rows)
                {
                    owners_ByNode.TryGetValue(row.Node.Id, out List<NodeUser>? owners);
                    nodeJobs_ByNode.TryGetValue(row.Node.Id, out List<DiGi.Node.Classes.NodeJob>? nodeJobs);
                    result.Add(new NodeAdminMachineResult(row.Node, owners, nodeJobs, row.DisputedJobId, row.DisputeEvidenceJson));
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
