using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The reads and actions of the operator routes that are not a stop of the service: the machine and job lists, the clearing of a dispute, the withdrawal of a package, the disconnection of an account and the lookup of a published package (04, operator routes; 04 §5.2, 06 §7). The stops themselves are in the sweep half of this class.
    /// </summary>
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Reads every machine that was not removed, for the operator.
        /// </summary>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machines, the oldest first; null without a connection.</returns>
        public async Task<List<NodeAdminMachineResult>?> NodeAdminMachineResultsAsync(DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAdminMachineResultsAsync(npgsqlConnection, graceEndsAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the jobs of every account for the operator, newest first.
        /// </summary>
        /// <param name="nodeJobStatus">Only jobs that read as this status, or null for any.</param>
        /// <param name="nodeId">Only jobs of this machine, or null for any.</param>
        /// <param name="count">The largest number of jobs to return.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs; null without a connection.</returns>
        public async Task<List<NodeAdminJob>?> NodeAdminJobsAsync(NodeJobStatus? nodeJobStatus = null, Guid? nodeId = null, int count = 100, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(npgsqlConnection, nodeJobStatus, nodeId, count, graceEndsAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the workflows of every account for the operator, newest first.
        /// </summary>
        /// <param name="nodeWorkflowStatus">Only workflows in this status, or null for any.</param>
        /// <param name="nodeId">Only workflows of this machine, or null for any.</param>
        /// <param name="count">The largest number of workflows to return.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflows; null without a connection.</returns>
        public async Task<List<NodeAdminWorkflow>?> NodeAdminWorkflowsAsync(NodeWorkflowStatus? nodeWorkflowStatus = null, Guid? nodeId = null, int count = 100, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(npgsqlConnection, nodeWorkflowStatus, nodeId, count, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads every package for the operator, the withdrawn ones too, without its content.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The packages ordered by name, the newest first; null without a connection.</returns>
        public async Task<List<NodeAdminPackage>?> NodeAdminPackagesAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAdminPackagesAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Clears the dispute mark of a machine for the operator and tells its owners.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="reason">Why the operator clears the mark.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request.</returns>
        public async Task<Enums.NodeTransitionOutcome> ClearNodeDisputeAsync(Guid nodeId, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return Enums.NodeTransitionOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(npgsqlConnection, nodeId, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Withdraws a package for the operator; its running jobs finish.
        /// </summary>
        /// <param name="packageId">The package.</param>
        /// <param name="reason">Why the operator withdraws it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request.</returns>
        public async Task<Enums.NodeTransitionOutcome> DisableNodePackageAsync(Guid packageId, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return Enums.NodeTransitionOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(npgsqlConnection, packageId, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// "Disconnect all machines of this account": ends its jobs, removes its machines and tells it once.
        /// </summary>
        /// <param name="nodeUser">The account to disconnect.</param>
        /// <param name="reason">Why the operator does it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, the numbers of machines and jobs it ended, and the machines to wake.</returns>
        public async Task<NodeDisconnectResult> DisconnectNodeAccountAsync(NodeUser? nodeUser, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeDisconnectResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DisconnectNodeAccountAsync(nodeUser, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the id of the package stored for a content address.
        /// </summary>
        /// <param name="sha256">The SHA-256 of the ZIP, lowercase hexadecimal.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id, or null when no package has that hash, when the input is blank, or without a connection.</returns>
        public async Task<Guid?> NodePackageIdBySha256Async(string? sha256, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(npgsqlConnection, sha256, commandTimeout, cancellationToken);
        }
    }
}
