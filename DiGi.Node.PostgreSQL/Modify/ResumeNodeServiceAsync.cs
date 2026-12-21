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
        /// Ends the stop of the whole service, so waiting jobs can be claimed again. The caller starts the startup grace anew.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="reason">Why the operator turns the service on.</param>
        /// <param name="nodeStartupGrace">The grace that starts anew, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the number of jobs it ended.</returns>
        public static async Task<NodeStopResult> ResumeNodeServiceAsync(this NpgsqlConnection? npgsqlConnection, string? reason, NodeStartupGrace? nodeStartupGrace, int commandTimeout = 30, CancellationToken cancellationToken = default)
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

            // Before the commit: the sweep must not see the service on and the grace not yet running.
            nodeStartupGrace?.Restart();

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.ServiceStop} SET resumed_at = now(), resume_reason = @reason WHERE resumed_at IS NULL;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    return new NodeStopResult(NodeTransitionOutcome.Repeated);
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the service is on again; reason {Reason}", nameof(ResumeNodeServiceAsync), reason!);

            return new NodeStopResult(NodeTransitionOutcome.Done);
        }
    }
}
