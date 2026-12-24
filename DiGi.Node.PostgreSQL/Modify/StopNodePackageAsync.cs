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
        /// "Stop now" of one package (04 §5.1, D93): withdraws it, records the stop (<c>stopped_at</c>, the first one kept) and ends each of its jobs that is not finished, waiting ones included, in one step. A result of an ended job is refused.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="packageId">The package.</param>
        /// <param name="reason">Why the operator stops it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the number of jobs it ended.</returns>
        public static async Task<NodeStopResult> StopNodePackageAsync(this NpgsqlConnection? npgsqlConnection, Guid packageId, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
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

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Package} SET disabled_at = COALESCE(disabled_at, now()), stopped_at = COALESCE(stopped_at, now()) WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = packageId });

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    return new NodeStopResult(NodeTransitionOutcome.NotFound);
                }
            }

            string commandText_Cancel = $@"
                UPDATE {Constants.TableName.Job} SET status = 12, reason = 27, finished_at = now(), interrupted_at = NULL, job_token_hash = NULL,
                    delivery_token_hash = NULL, delivery_token_claim_id = NULL, delivery_token_expires_at = NULL
                WHERE package_id = @package_id AND status < 10
                RETURNING id;";

            List<Guid> ids = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Cancel, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_id", NpgsqlDbType.Uuid) { Value = packageId });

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
            await npgsqlConnection.StopNodeWorkflowsAsync(packageId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: package {PackageId} is stopped, {Count} jobs ended; reason {Reason}", nameof(StopNodePackageAsync), packageId, ids.Count, reason!);

            return new NodeStopResult(NodeTransitionOutcome.Done, ids.Count);
        }
    }
}
