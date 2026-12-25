using DiGi.Node.Enums;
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
        /// Switches all AI models of an account off or on (19 §3). Pausing ends every waiting request; jobs that exist go on unless
        /// asked. Switching them on again loosens, so it needs a fresh session.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="isPaused">Whether to pause.</param>
        /// <param name="isCancelJobs">Whether to also cancel the queued and running jobs the models started.</param>
        /// <param name="isSessionFresh">Whether the user signed in within the last hour.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened and the machines that have to stop a job.</returns>
        public static async Task<(NodeAiOutcome Outcome, List<Guid> NodeIds)> SetNodeAiPauseAsync(this NpgsqlConnection? npgsqlConnection, int userId, bool isPaused, bool isCancelJobs, bool isSessionFresh, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return (NodeAiOutcome.Undefined, []);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            if (!isPaused && !isSessionFresh && await npgsqlConnection.IsNodeAiPausedAsync(userId, commandTimeout, cancellationToken))
            {
                return (NodeAiOutcome.SessionNotFresh, []);
            }

            string commandText = isPaused
                ? $"INSERT INTO {Constants.TableName.AiPause} (user_id) VALUES (@user_id) ON CONFLICT (user_id) DO NOTHING;"
                : $"DELETE FROM {Constants.TableName.AiPause} WHERE user_id = @user_id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<Guid> nodeIds = [];
            if (isPaused)
            {
                if (await npgsqlConnection.CancelNodeAiJobsAsync(userId, null, null, true, NodeJobReason.AiPaused, NodeEventActor.User, commandTimeout, cancellationToken) is null)
                {
                    return (NodeAiOutcome.Undefined, []);
                }

                if (isCancelJobs)
                {
                    List<Guid>? nodeIds_Cancel = await npgsqlConnection.CancelNodeAiJobsAsync(userId, null, null, false, NodeJobReason.AiPaused, NodeEventActor.User, commandTimeout, cancellationToken);
                    if (nodeIds_Cancel is null)
                    {
                        return (NodeAiOutcome.Undefined, []);
                    }

                    nodeIds = nodeIds_Cancel;
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            return (NodeAiOutcome.Done, nodeIds);
        }
    }
}
