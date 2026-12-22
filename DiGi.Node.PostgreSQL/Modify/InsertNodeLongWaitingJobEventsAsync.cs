using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
    public static partial class Modify
    {
        /// <summary>
        /// Tells the creator of each single job that has waited for a machine for all but one day of <c>jobs.waitingDays</c> that it ends tomorrow (17 §3.3, D95), once for each time it began to wait.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection or readable settings.</returns>
        public static async Task<int> InsertNodeLongWaitingJobEventsAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return -1;
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(null, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return -1;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            string commandText = $@"
                SELECT j.id FROM {Constants.TableName.Job} j
                WHERE j.status = {((int)NodeJobStatus.Queued).ToString(CultureInfo.InvariantCulture)} AND j.workflow_id IS NULL
                  AND GREATEST(j.created_at, j.interrupted_at, j.handed_back_at) < now() - @warning
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Event} e WHERE e.job_id = j.id AND e.type = {((int)NodeEventType.JobWaitingLong).ToString(CultureInfo.InvariantCulture)} AND e.created_at > GREATEST(j.created_at, j.interrupted_at, j.handed_back_at))
                ORDER BY j.created_at LIMIT 1000;";

            List<Guid> ids = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("warning", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(nodeSettingResults.First(x => x.Key == "jobs.waitingDays").Value - 1) });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    ids.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            int result = await npgsqlConnection.InsertNodeJobEventAsync(ids, NodeEventType.JobWaitingLong, NodeEventSeverity.Warning, NodeEventActor.System, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return result;
        }
    }
}
