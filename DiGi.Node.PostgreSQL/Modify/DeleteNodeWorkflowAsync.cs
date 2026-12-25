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
        /// Deletes an ended workflow of an account as a whole, with its steps, jobs and what is only theirs (<see cref="DeleteNodeRunRecordsAsync"/>). It cannot be undone. Data a sink has stored in a shared table stays.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account that started it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeTransitionOutcome.Done"/> when it is gone; <see cref="NodeTransitionOutcome.NotFound"/> for a workflow that is not the account's; <see cref="NodeTransitionOutcome.Conflict"/> while it, or one of its jobs, has not ended; <see cref="NodeTransitionOutcome.Undefined"/> when nothing could be done.</returns>
        public static async Task<NodeTransitionOutcome> DeleteNodeWorkflowAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new($"SELECT status FROM {Constants.TableName.Workflow} WHERE id = @id AND owner_user_id = @user_id FOR UPDATE;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not short status)
                {
                    return NodeTransitionOutcome.NotFound;
                }

                if (status < (short)DiGi.Node.Enums.NodeWorkflowStatus.Succeeded)
                {
                    return NodeTransitionOutcome.Conflict;
                }
            }

            // A cancelled workflow has ended while a machine may still be stopping one of its jobs.
            List<Guid> jobIds = [];
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT id, status FROM {Constants.TableName.Job} WHERE workflow_id = @id AND user_id = @user_id FOR UPDATE;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    if (npgsqlDataReader.GetInt16(1) < (short)DiGi.Node.Enums.NodeJobStatus.Succeeded)
                    {
                        return NodeTransitionOutcome.Conflict;
                    }

                    jobIds.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            if (!await npgsqlConnection.DeleteNodeRunRecordsAsync(userId, [.. jobIds], workflowId, commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return NodeTransitionOutcome.Done;
        }
    }
}
