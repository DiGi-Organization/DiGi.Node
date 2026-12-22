using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the machines an account has an accepted grant on, with that grant, the queued jobs that name each, the jobs each holds and what the running ones reserve of its budget.
        /// <para>A removed machine and an ended grant are not listed. The members of a shared machine get it too: what they may see of it is decided by the caller (15 §7).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="graceEndsAt">The end of the startup grace, for the derived status of the held jobs.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machines, oldest first; empty when there are none; null without a connection.</returns>
        public static async Task<List<NodeUserMachineResult>?> NodeUserMachineResultsAsync(this NpgsqlConnection? npgsqlConnection, int userId, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string status_Queued = ((int)NodeJobStatus.Queued).ToString(CultureInfo.InvariantCulture);
            string status_Held = string.Join(", ", (int)NodeJobStatus.Claimed, (int)NodeJobStatus.Running, (int)NodeJobStatus.CancelRequested, (int)NodeJobStatus.Interrupted);

            try
            {
                string commandText = $@"
                    SELECT n.*, a.role AS access_role, a.is_default AS access_is_default, a.allow_user_packages AS access_allow_user_packages, a.allow_write AS access_allow_write,
                        (SELECT count(*) FROM {Constants.TableName.Job} j WHERE j.node_id = n.id AND j.status = {status_Queued}) AS queued_jobs
                    FROM {Constants.TableName.Node} n
                    JOIN {Constants.TableName.NodeAccess} a ON a.node_id = n.id
                    WHERE a.user_id = @user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL
                    ORDER BY n.created_at, n.id;";

                List<(DiGi.Node.Classes.Node Node, NodeAccessRole Role, bool IsDefault, bool AllowUserPackages, bool AllowWrite, int QueuedJobs)> rows = [];

                await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        DiGi.Node.Classes.Node? node = npgsqlDataReader.Node();
                        if (node is null)
                        {
                            continue;
                        }

                        rows.Add((node, (NodeAccessRole)(short)npgsqlDataReader["access_role"], (bool)npgsqlDataReader["access_is_default"], (bool)npgsqlDataReader["access_allow_user_packages"], (bool)npgsqlDataReader["access_allow_write"], (int)(long)npgsqlDataReader["queued_jobs"]));
                    }
                }

                Dictionary<Guid, List<DiGi.Node.Classes.NodeJob>> nodeJobs_ByNode = [];
                Dictionary<Guid, (int Threads, int MemoryMiB)> reservations_ByNode = [];
                if (rows.Count > 0)
                {
                    Guid[] nodeIds = new Guid[rows.Count];
                    for (int i = 0; i < rows.Count; i++)
                    {
                        nodeIds[i] = rows[i].Node.Id;
                    }

                    await using NpgsqlCommand npgsqlCommand = new($"SELECT *, now() AS now FROM {Constants.TableName.Job} WHERE claimed_node_id = ANY (@node_ids) AND status IN ({status_Held});", npgsqlConnection);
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

                        // The reservations count for the same jobs as the claim counts them for (05 §4), with the status the job reads as now.
                        if (nodeJob.Status is NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested)
                        {
                            reservations_ByNode.TryGetValue(nodeId, out (int Threads, int MemoryMiB) reservation);
                            reservations_ByNode[nodeId] = (reservation.Threads + (int)npgsqlDataReader["reserved_threads"], reservation.MemoryMiB + (int)npgsqlDataReader["reserved_memory_mib"]);
                        }
                    }
                }

                List<NodeUserMachineResult> nodeUserMachineResults = [];
                foreach ((DiGi.Node.Classes.Node Node, NodeAccessRole Role, bool IsDefault, bool AllowUserPackages, bool AllowWrite, int QueuedJobs) row in rows)
                {
                    nodeJobs_ByNode.TryGetValue(row.Node.Id, out List<DiGi.Node.Classes.NodeJob>? nodeJobs);
                    reservations_ByNode.TryGetValue(row.Node.Id, out (int Threads, int MemoryMiB) reservation);
                    nodeUserMachineResults.Add(new NodeUserMachineResult(row.Node, row.Role, row.IsDefault, row.AllowUserPackages, row.AllowWrite, row.QueuedJobs, nodeJobs, reservation.Threads, reservation.MemoryMiB));
                }

                return nodeUserMachineResults;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}
