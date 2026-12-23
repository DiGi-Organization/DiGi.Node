using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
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
        /// "Stop now, everything" (04 §5.1, D93): stores the stop, so it survives a restart, and ends every job a machine holds or may take back, in one step.
        /// <para>Waiting jobs stay queued until the stop is ended. A result of an ended job is refused. While the stop is open nothing is claimed, taken back or created.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="reason">Why the operator stops the service.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the number of jobs it ended.</returns>
        public static async Task<NodeStopResult> StopNodeServiceAsync(this NpgsqlConnection? npgsqlConnection, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeStopResult(NodeTransitionOutcome.Undefined);
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return new NodeStopResult(NodeTransitionOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeStopResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // Exclusive: a claim, resume or result already under way finishes first, and none starts until the stop is committed.
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"INSERT INTO {Constants.TableName.ServiceStop} (id, stop_reason) VALUES (gen_random_uuid(), @reason) ON CONFLICT DO NOTHING;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    return new NodeStopResult(NodeTransitionOutcome.Repeated);
                }
            }

            string commandText_Cancel = $@"
                UPDATE {Constants.TableName.Job} SET status = 12, reason = 27, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL,
                    delivery_token_hash = NULL, delivery_token_claim_id = NULL, delivery_token_expires_at = NULL
                WHERE status IN (2, 3, 4, 5)
                RETURNING id;";

            List<Guid> ids = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Cancel, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    ids.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            string commandText_Claim = $@"
                UPDATE {Constants.TableName.JobClaim} c SET ended_at = COALESCE(c.ended_at, now()), end_status = 12, reason = 27
                FROM {Constants.TableName.Job} j
                WHERE j.id = ANY (@ids) AND c.id = j.claim_id AND c.ended_at IS NULL;";

            foreach (Guid[] ids_Batch in ids.Chunk(1000))
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText_Claim, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = ids_Batch });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.InsertNodeJobEventAsync(ids, NodeEventType.JobCanceled, NodeEventSeverity.Warning, NodeEventActor.System, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            await npgsqlConnection.StopNodeWorkflowsAsync(commandTimeout: commandTimeout, cancellationToken: cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the service is stopped, {Count} jobs ended; reason {Reason}", nameof(StopNodeServiceAsync), ids.Count, reason!);

            return new NodeStopResult(NodeTransitionOutcome.Done, ids.Count);
        }
    }
}
