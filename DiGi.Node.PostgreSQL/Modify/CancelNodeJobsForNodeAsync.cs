using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Cancels every job that names one machine and is not finished yet, when the machine goes away. It is called inside the transaction of the change it belongs to.
        /// <para>Exactly the transitions of <see cref="CancelNodeJobAsync"/>: a job with a live claim is asked to stop and ends when its machine confirms or its lease runs out; a job without one ends at once. Jobs with a wider target are not touched.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeId">The machine the jobs name.</param>
        /// <param name="nodeJobReason">Why the jobs end.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of jobs changed, or -1 without a connection.</returns>
        public static async Task<int> CancelNodeJobsForNodeAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, DiGi.Node.Enums.NodeJobReason nodeJobReason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            List<Guid> jobIds_Requested = [];
            List<Guid> jobIds_Canceled = [];
            List<Guid> claimIds_Ended = [];

            string commandText = $@"SELECT id, status, claim_id FROM {Constants.TableName.Job} WHERE node_id = @node_id AND status < 10 FOR UPDATE;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    Guid jobId = npgsqlDataReader.GetGuid(0);
                    NodeJobStatus nodeJobStatus = (NodeJobStatus)npgsqlDataReader.GetInt16(1);
                    Guid? claimId = npgsqlDataReader["claim_id"] as Guid?;

                    if (nodeJobStatus is NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested)
                    {
                        // A job with a live claim is asked to stop; it ends when its machine confirms or its lease runs out.
                        jobIds_Requested.Add(jobId);
                    }
                    else
                    {
                        // A job without a live claim ends at once.
                        jobIds_Canceled.Add(jobId);

                        if (nodeJobStatus == NodeJobStatus.Interrupted && claimId is Guid claimId_Ended)
                        {
                            claimIds_Ended.Add(claimId_Ended);
                        }
                    }
                }
            }

            string commandText_Requested = $"UPDATE {Constants.TableName.Job} SET status = 4, reason = @reason WHERE id = ANY(@ids);";
            string commandText_Canceled = $"UPDATE {Constants.TableName.Job} SET status = 12, reason = @reason, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL WHERE id = ANY(@ids);";

            foreach (Guid[] jobIds_Batch in jobIds_Requested.Chunk(1000))
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText_Requested, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = jobIds_Batch });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (Guid[] jobIds_Batch in jobIds_Canceled.Chunk(1000))
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText_Canceled, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = jobIds_Batch });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (Guid claimId_Ended in claimIds_Ended)
            {
                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId_Ended, NodeJobStatus.Canceled, nodeJobReason, null, commandTimeout, cancellationToken);
            }

            await npgsqlConnection.InsertNodeJobEventAsync(jobIds_Canceled, NodeEventType.JobCanceled, nodeJobReason == NodeJobReason.User ? NodeEventSeverity.Notice : NodeEventSeverity.Warning, nodeJobReason == NodeJobReason.User ? NodeEventActor.User : NodeEventActor.NodeOwner, commandTimeout, cancellationToken);

            return jobIds_Requested.Count + jobIds_Canceled.Count;
        }
    }
}
