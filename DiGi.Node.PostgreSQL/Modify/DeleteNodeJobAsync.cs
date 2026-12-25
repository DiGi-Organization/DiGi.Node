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
        /// Deletes an ended job of an account, that is not part of a workflow, with what is only its own (<see cref="DeleteNodeRunRecordsAsync"/>). It cannot be undone.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account that started it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeTransitionOutcome.Done"/> when it is gone; <see cref="NodeTransitionOutcome.NotFound"/> for a job that is not the account's; <see cref="NodeTransitionOutcome.Conflict"/> for a job that has not ended; <see cref="NodeTransitionOutcome.Invalid"/> for a job of a workflow, which goes with its workflow; <see cref="NodeTransitionOutcome.Undefined"/> when nothing could be done.</returns>
        public static async Task<NodeTransitionOutcome> DeleteNodeJobAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new($"SELECT status, workflow_id FROM {Constants.TableName.Job} WHERE id = @id AND user_id = @user_id FOR UPDATE;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return NodeTransitionOutcome.NotFound;
                }

                if (!npgsqlDataReader.IsDBNull(1))
                {
                    return NodeTransitionOutcome.Invalid;
                }

                if (npgsqlDataReader.GetInt16(0) < (short)DiGi.Node.Enums.NodeJobStatus.Succeeded)
                {
                    return NodeTransitionOutcome.Conflict;
                }
            }

            if (!await npgsqlConnection.DeleteNodeRunRecordsAsync(userId, [jobId], null, commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return NodeTransitionOutcome.Done;
        }
    }
}
