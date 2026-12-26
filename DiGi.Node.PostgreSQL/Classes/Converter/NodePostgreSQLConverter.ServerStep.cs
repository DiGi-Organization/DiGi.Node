using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <inheritdoc cref="Query.NodeServerStepSourceResultsAsync(NpgsqlConnection?, Guid, IEnumerable{string}?, int, CancellationToken)"/>
        public async Task<List<NodeServerStepSourceResult>?> NodeServerStepSourceResultsAsync(Guid workflowId, IEnumerable<string>? sha256s, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(npgsqlConnection, workflowId, sha256s, commandTimeout, cancellationToken);
        }

        /// <inheritdoc cref="Query.NodeWorkflowStepArtifactsAsync(NpgsqlConnection?, Guid, string?, int, CancellationToken)"/>
        public async Task<HashSet<string>?> NodeWorkflowStepArtifactsAsync(Guid workflowId, string? packageName, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(npgsqlConnection, workflowId, packageName, commandTimeout, cancellationToken);
        }

        /// <inheritdoc cref="Query.HasNodeWorkflowMapQuotaAsync(NpgsqlConnection?, Guid, string?, long, int, CancellationToken)"/>
        public async Task<bool?> HasNodeWorkflowMapQuotaAsync(Guid workflowId, string? binding, long elementCount, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(npgsqlConnection, workflowId, binding, elementCount, commandTimeout, cancellationToken);
        }

        /// <inheritdoc cref="Modify.SetNodeDisputeAsync(NpgsqlConnection?, Guid, Guid, Guid, JsonObject?, int, CancellationToken)"/>
        public async Task<NodeDisputeResult> SetNodeDisputeAsync(Guid nodeId, Guid jobId, Guid workflowId, JsonObject? jsonObject_Evidence, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeDisputeResult(NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(npgsqlConnection, nodeId, jobId, workflowId, jsonObject_Evidence, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Tells the account of a workflow that its results were kept as its own output and not written to the shared table (17 §3).
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="why"><c>SharedDataWriter</c> or <c>SolverVersion</c>.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events stored, or -1 when it could not be done.</returns>
        public async Task<int> InsertNodeResultsKeptPrivateEventAsync(Guid workflowId, string why, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(npgsqlConnection, [workflowId], NodeEventType.ResultsKeptPrivate, NodeEventSeverity.Info, NodeEventActor.System, new JsonObject() { ["why"] = why }, commandTimeout, cancellationToken);
        }
    }
}
