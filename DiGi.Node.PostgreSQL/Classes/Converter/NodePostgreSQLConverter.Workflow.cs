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
    /// <summary>
    /// The workflows in the database <c>node_main</c>: start, advance, cancel and reads.
    /// </summary>
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Stores a new workflow with its steps, all waiting.
        /// </summary>
        /// <param name="nodeWorkflowRun">The run.</param>
        /// <param name="reservedBytes">The storage to reserve for its outputs.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened, and the workflow.</returns>
        public async Task<NodeWorkflowInsertResult> InsertNodeWorkflowAsync(NodeWorkflowRun? nodeWorkflowRun, long reservedBytes, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(npgsqlConnection, nodeWorkflowRun, reservedBytes, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Does everything a running workflow is ready for. It may be called at any time and as often as wanted.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="nodeWorkflowFiles">The files of the artifacts.</param>
        /// <param name="func_PreferredNodeIds">Ranks the machines for the head start of a single job, or null for none.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs, or null for no minimum.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What changed.</returns>
        public async Task<NodeWorkflowAdvanceResult> AdvanceNodeWorkflowAsync(Guid workflowId, NodeWorkflowFiles? nodeWorkflowFiles, Func<PackageManifest?, NodeJobTarget, List<Guid>>? func_PreferredNodeIds, int? minimumWindowsBuild, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(npgsqlConnection, workflowId, nodeWorkflowFiles, func_PreferredNodeIds, minimumWindowsBuild, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Cancels a workflow for its owner.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the workflow after it.</returns>
        public async Task<(NodeTransitionOutcome Outcome, NodeWorkflowAdvanceResult? NodeWorkflowAdvanceResult)> CancelNodeWorkflowAsync(Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return (NodeTransitionOutcome.Undefined, null);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(npgsqlConnection, workflowId, userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Gives a date to every artifact that no running workflow uses any more.
        /// </summary>
        /// <param name="nodeSettingResults">The settings, for the time artifacts are kept.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of artifacts, or null when nothing could be done.</returns>
        public async Task<int?> ReleaseNodeWorkflowArtifactsAsync(List<NodeSettingResult>? nodeSettingResults, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(npgsqlConnection, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Looks for the workflow an earlier request with the same id made.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="requestId">The id of the request.</param>
        /// <param name="name">The name of the workflow asked for.</param>
        /// <param name="version">The version of the workflow asked for.</param>
        /// <param name="parametersJson">The values of the parameters.</param>
        /// <param name="nodeJobTarget">Which machines may run its jobs.</param>
        /// <param name="nodeId">The machine, when the target is one machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Repeated or Conflict with the workflow, or null when there was none.</returns>
        public async Task<NodeWorkflowInsertResult?> NodeWorkflowIdByRequestIdAsync(
            int userId,
            Guid requestId,
            string? name,
            string? version,
            string? parametersJson,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(npgsqlConnection, userId, requestId, name, version, parametersJson, nodeJobTarget, nodeId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Reads the workflows of an account, the newest first.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="count">The largest number to read.</param>
        /// <param name="nodeWorkflowStatus">The status to read, or null for all.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflows, or null without a connection.</returns>
        public async Task<List<NodeWorkflowResult>?> NodeWorkflowResultsAsync(int userId, int count, NodeWorkflowStatus? nodeWorkflowStatus, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(npgsqlConnection, userId, count, nodeWorkflowStatus, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Reads one workflow of an account with its steps and its result.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflow, or null when there is none.</returns>
        public async Task<NodeWorkflowDetailsResult?> NodeWorkflowDetailsResultAsync(Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(npgsqlConnection, workflowId, userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Gets the running workflows, the oldest first.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The ids of the workflows, or null without a connection.</returns>
        public async Task<List<Guid>?> ActiveNodeWorkflowIdsAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.ActiveNodeWorkflowIdsAsync(npgsqlConnection, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Gets the account a workflow belongs to.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id of the account, or null when there is no such workflow.</returns>
        public async Task<int?> NodeWorkflowOwnerUserIdAsync(Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeWorkflowOwnerUserIdAsync(npgsqlConnection, workflowId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Gets the workflow a job belongs to.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id of the workflow, or null for a single job.</returns>
        public async Task<Guid?> NodeJobWorkflowIdAsync(Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobWorkflowIdAsync(npgsqlConnection, jobId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Reads system packages, the disabled ones too.
        /// </summary>
        /// <param name="keys">The packages, each by its SHA-256 or as name@version.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The packages found, or null without a connection.</returns>
        public async Task<List<NodePackage>?> NodeSystemPackagesAsync(IEnumerable<string>? keys, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeSystemPackagesAsync(npgsqlConnection, keys, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Reads what a workflow must know of artifacts the account has a reference for.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="sha256s">The ids of the artifacts.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifacts found, by their ids, or null without a connection.</returns>
        public async Task<Dictionary<string, NodeArtifactItem>?> NodeArtifactItemsAsync(int userId, IEnumerable<string>? sha256s, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(npgsqlConnection, userId, sha256s, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
        }
    }
}
