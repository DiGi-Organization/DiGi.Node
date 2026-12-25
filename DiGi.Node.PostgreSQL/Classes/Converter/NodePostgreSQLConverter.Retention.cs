using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Brings node_main in line with the accounts that exist.
        /// </summary>
        /// <param name="userDirectory">The directory of the accounts.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What changed, or null when nothing could be done.</returns>
        public async Task<NodeReconcileResult?> ReconcileNodeAccountsAsync(IUserDirectory? userDirectory, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ReconcileNodeAccountsAsync(userDirectory, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes what is older than its retention period.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What was deleted, or null when the settings could not be read.</returns>
        public async Task<NodeRetentionResult?> DeleteExpiredNodeDataAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DeleteExpiredNodeDataAsync(commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes an ended job of an account, that is not part of a workflow. It cannot be undone.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account that started it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of it; see <see cref="DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync"/>.</returns>
        public async Task<NodeTransitionOutcome> DeleteNodeJobAsync(Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeTransitionOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(npgsqlConnection, jobId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes an ended workflow of an account with its steps and jobs. It cannot be undone.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account that started it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of it; see <see cref="DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync"/>.</returns>
        public async Task<NodeTransitionOutcome> DeleteNodeWorkflowAsync(Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeTransitionOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(npgsqlConnection, workflowId, userId, commandTimeout, cancellationToken);
        }
    }
}
