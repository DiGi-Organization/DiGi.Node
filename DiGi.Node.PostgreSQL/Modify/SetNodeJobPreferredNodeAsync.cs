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
        /// Gives a new job its head start (D57): the first ranked machine the claim itself would give this job to may take it before the others, for a few seconds. Call it in the transaction that makes the job, while the job is still invisible to everybody else.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside the transaction.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="preferredNodeIds">The machines from the best one down, or null for no head start.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs, or null for no minimum.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine with the head start, or null when there is none.</returns>
        public static async Task<Guid?> SetNodeJobPreferredNodeAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, IEnumerable<Guid>? preferredNodeIds, int? minimumWindowsBuild, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            foreach (Guid nodeId in preferredNodeIds ?? [])
            {
                if (await DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(npgsqlConnection, nodeId, minimumWindowsBuild, jobId, commandTimeout: commandTimeout, cancellationToken: cancellationToken) != true)
                {
                    continue;
                }

                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET preferred_node_id = @preferred_node_id, preferred_until = now() + @head_start WHERE id = @id;", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("preferred_node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("head_start", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.HeadStart });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);

                return nodeId;
            }

            return null;
        }
    }
}
