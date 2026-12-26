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
        /// The user's Deny for a job of an AI model that waits (19 §5): cancelled with the reason ApprovalDenied.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened.</returns>
        public static async Task<NodeAiOutcome> DenyNodeJobAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeAiOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            string commandText = $@"
                UPDATE {Constants.TableName.Job} SET status = 12, reason = @reason, finished_at = now()
                WHERE id = @id AND user_id = @user_id AND workflow_id IS NULL AND status = 6;";

            int count;
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)NodeJobReason.ApprovalDenied });
                count = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            if (count == 0)
            {
                await using NpgsqlCommand npgsqlCommand = new($"SELECT reason FROM {Constants.TableName.Job} WHERE id = @id AND user_id = @user_id AND workflow_id IS NULL;", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is short reason
                    ? reason == (short)NodeJobReason.ApprovalDenied ? NodeAiOutcome.Repeated : NodeAiOutcome.Conflict
                    : NodeAiOutcome.NotFound;
            }

            await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobCanceled, NodeEventSeverity.Notice, NodeEventActor.User, commandTimeout, cancellationToken);
            await npgsqlConnection.ResolveNodeDecisionsAsync([userId], commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return NodeAiOutcome.Done;
        }
    }
}
