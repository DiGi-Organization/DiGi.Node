using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Reads the saved setups of an account with their last run.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="id">One setup, or null for all of them.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The setups ordered by name, or null without a connection.</returns>
        public async Task<List<NodeRunSetupResult>?> NodeRunSetupResultsAsync(int userId, Guid? id = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(npgsqlConnection, userId, id, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the newest enabled version of each named script.
        /// </summary>
        /// <param name="names">The names of the scripts.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The versions by name and trust, or null without a connection.</returns>
        public async Task<Dictionary<(string Name, PackageTrust Trust), NodePackage>?> NodePackagesNewestAsync(IEnumerable<string>? names, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(npgsqlConnection, names, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Whether a job of an account is a step of a workflow.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True or false, or null when the account has no such job or without a connection.</returns>
        public async Task<bool?> IsNodeJobOfWorkflowAsync(Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(npgsqlConnection, jobId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores a new saved setup of an account.
        /// </summary>
        /// <param name="nodeRunSetup">The setup.</param>
        /// <param name="userId">The account.</param>
        /// <param name="countMax">The most setups an account may hold.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened; <see cref="NodeInsertOutcome.Unavailable"/> without a connection.</returns>
        public async Task<NodeInsertOutcome> InsertNodeRunSetupAsync(NodeRunSetup nodeRunSetup, int userId, long countMax, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeInsertOutcome.Unavailable;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(npgsqlConnection, nodeRunSetup, userId, countMax, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Writes a changed saved setup of an account.
        /// </summary>
        /// <param name="nodeRunSetup">The setup as it shall be.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened; <see cref="NodeInsertOutcome.Unavailable"/> without a connection.</returns>
        public async Task<NodeInsertOutcome> UpdateNodeRunSetupAsync(NodeRunSetup nodeRunSetup, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeInsertOutcome.Unavailable;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(npgsqlConnection, nodeRunSetup, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Deletes a saved setup of an account.
        /// </summary>
        /// <param name="id">The setup.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was deleted, false when the account has no such setup, null without a connection.</returns>
        public async Task<bool?> DeleteNodeRunSetupAsync(Guid id, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(npgsqlConnection, id, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records the run the user started from a saved setup.
        /// </summary>
        /// <param name="id">The setup.</param>
        /// <param name="userId">The account.</param>
        /// <param name="jobId">The job, or null for a workflow.</param>
        /// <param name="workflowId">The workflow, or null for a job.</param>
        /// <param name="version">The version that was run.</param>
        /// <param name="sharedDataWriter">Whether the account could write shared data.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was recorded, false when the account has no such setup, null without a connection.</returns>
        public async Task<bool?> SetNodeRunSetupRunAsync(
            Guid id,
            int userId,
            Guid? jobId,
            Guid? workflowId,
            string version,
            bool sharedDataWriter,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(npgsqlConnection, id, userId, jobId, workflowId, version, sharedDataWriter, commandTimeout, cancellationToken);
        }
    }
}
