using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Clears the dispute mark of a machine for the operator, however often it was marked before, and tells its owners (07 §6, D92). The mark, the disputed job and the evidence are removed in one step with the events.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="reason">Why the operator clears the mark.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeTransitionOutcome.Done"/> when the mark was cleared, <see cref="NodeTransitionOutcome.Repeated"/> when the machine has none, <see cref="NodeTransitionOutcome.NotFound"/> for no machine or a removed one, <see cref="NodeTransitionOutcome.Invalid"/> without a reason, <see cref="NodeTransitionOutcome.Undefined"/> without a database.</returns>
        public static async Task<NodeTransitionOutcome> ClearNodeDisputeAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return NodeTransitionOutcome.Undefined;
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return NodeTransitionOutcome.Invalid;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            bool isDisputed;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT disputed_at IS NOT NULL FROM {Constants.TableName.Node} WHERE id = @id AND revoked_at IS NULL FOR UPDATE;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not bool result)
                {
                    return NodeTransitionOutcome.NotFound;
                }

                isDisputed = result;
            }

            if (isDisputed)
            {
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Node} SET disputed_at = NULL, disputed_job_id = NULL, disputed_evidence = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.InsertNodeOwnerEventAsync(nodeId, NodeEventType.NodeDisputeCleared, NodeEventSeverity.Notice, NodeEventActor.Operator, commandTimeout, cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the operator cleared the dispute of machine {NodeId}, marked {Marked}; reason {Reason}", nameof(ClearNodeDisputeAsync), nodeId, isDisputed, reason!);

            return isDisputed ? NodeTransitionOutcome.Done : NodeTransitionOutcome.Repeated;
        }
    }
}
