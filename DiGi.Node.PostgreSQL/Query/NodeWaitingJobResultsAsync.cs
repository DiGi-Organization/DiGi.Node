using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the single queued jobs that have waited at least two minutes and were not told "cannot start" within the last hour (17 §7.2), oldest first. The caller applies the creator's own delay and decides whether a machine could start each.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="limit">The most jobs read.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs, or null without a connection.</returns>
        public static async Task<List<NodeWaitingJobResult>?> NodeWaitingJobResultsAsync(this NpgsqlConnection? npgsqlConnection, int limit = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT j.id, j.user_id, j.package_id, j.target, j.node_id, j.allowed_node_ids, GREATEST(j.created_at, j.interrupted_at, j.handed_back_at) AS waiting_since
                FROM {Constants.TableName.Job} j
                WHERE j.status = {((int)NodeJobStatus.Queued).ToString(CultureInfo.InvariantCulture)} AND j.workflow_id IS NULL
                  AND GREATEST(j.created_at, j.interrupted_at, j.handed_back_at) < now() - interval '2 minutes'
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Event} e WHERE e.job_id = j.id AND e.type = {((int)NodeEventType.JobCannotStart).ToString(CultureInfo.InvariantCulture)} AND e.created_at > now() - interval '1 hour')
                ORDER BY j.created_at LIMIT @limit;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("limit", NpgsqlDbType.Integer) { Value = limit });

            List<NodeWaitingJobResult> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(new NodeWaitingJobResult(
                    npgsqlDataReader.GetGuid(0),
                    npgsqlDataReader.GetInt32(1),
                    npgsqlDataReader.GetGuid(2),
                    (NodeJobTarget)npgsqlDataReader.GetInt16(3),
                    npgsqlDataReader.IsDBNull(4) ? null : npgsqlDataReader.GetGuid(4),
                    npgsqlDataReader.IsDBNull(5) ? null : [.. npgsqlDataReader.GetFieldValue<Guid[]>(5)],
                    new DateTimeOffset(npgsqlDataReader.GetDateTime(6))));
            }

            return result;
        }
    }
}
