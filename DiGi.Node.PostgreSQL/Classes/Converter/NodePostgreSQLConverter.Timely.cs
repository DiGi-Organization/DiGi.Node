using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Takes the lock of a timer pass, so that only one host sweeps at a time (17 §7.2).
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The lock to dispose when the pass ends, or null when another pass holds it or there is no connection.</returns>
        public async Task<NodeSweepLock?> NodeSweepLockAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            NodeSweepLock? result = null;
            try
            {
                await npgsqlConnection.OpenAsync(cancellationToken);
                NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

                await using NpgsqlCommand npgsqlCommand = new("SELECT pg_try_advisory_xact_lock(hashtext(@name));", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Sweep });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true)
                {
                    result = new NodeSweepLock(npgsqlConnection, npgsqlTransaction);
                }

                return result;
            }
            finally
            {
                if (result is null)
                {
                    await npgsqlConnection.DisposeAsync();
                }
            }
        }

        /// <summary>
        /// Disables the scripts that may no longer be queued. See <see cref="Modify.DisableOutdatedNodePackagesAsync"/>.
        /// </summary>
        /// <param name="solverVersion">The solver version of the server, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<int> DisableOutdatedNodePackagesAsync(int? solverVersion, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DisableOutdatedNodePackagesAsync(solverVersion, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Writes the events that only time causes for a machine. See <see cref="Modify.InsertNodeMachineTimelyEventsAsync"/>.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<int> InsertNodeMachineTimelyEventsAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeMachineTimelyEventsAsync(commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Tells the creator of each job that waited almost too long. See <see cref="Modify.InsertNodeLongWaitingJobEventsAsync"/>.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<int> InsertNodeLongWaitingJobEventsAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeLongWaitingJobEventsAsync(commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the queued jobs that may be told they cannot start. See <see cref="Query.NodeWaitingJobResultsAsync"/>.
        /// </summary>
        /// <param name="limit">The most rows read.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<List<NodeWaitingJobResult>?> NodeWaitingJobResultsAsync(int limit = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeWaitingJobResultsAsync(limit, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the running workflows of which no job is on a machine. See <see cref="Query.NodeWaitingWorkflowResultsAsync"/>.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<List<NodeWaitingWorkflowResult>?> NodeWaitingWorkflowResultsAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeWaitingWorkflowResultsAsync(commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores which workflows cannot go on now and tells about those that are stuck. See <see cref="Modify.SetNodeStuckWorkflowsAsync"/>.
        /// </summary>
        /// <param name="workflowIds">Every workflow that cannot go on now.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<int> SetNodeStuckWorkflowsAsync(IEnumerable<Guid>? workflowIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeStuckWorkflowsAsync(workflowIds, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the events no mail sender has taken yet. See <see cref="Query.NodePendingMailEventsAsync"/>.
        /// </summary>
        /// <param name="limit">The most rows read.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<List<(NodeUser NodeUser, List<NodeEvent> NodeEvents)>?> NodePendingMailEventsAsync(int limit = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodePendingMailEventsAsync(limit, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records the events the mail sender took. See <see cref="Modify.SetNodeEventsEmailedAsync"/>.
        /// </summary>
        /// <param name="ids">The events the sender took.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<int> SetNodeEventsEmailedAsync(IEnumerable<Guid>? ids, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeEventsEmailedAsync(ids, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records one event about each job for its creator. See <see cref="Modify.InsertNodeJobEventAsync"/>.
        /// </summary>
        /// <param name="jobIds">The jobs.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the database operation, or its answer without a connection.</returns>
        public async Task<int> InsertNodeJobEventAsync(IEnumerable<Guid>? jobIds, NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity, NodeEventActor nodeEventActor, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeJobEventAsync(jobIds, nodeEventType, nodeEventSeverity, nodeEventActor, commandTimeout, cancellationToken);
        }
    }
}
