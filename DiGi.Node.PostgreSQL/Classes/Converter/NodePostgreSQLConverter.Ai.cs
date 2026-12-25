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
        /// Says whether all AI models of an account are paused.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<bool?> IsNodeAiPausedAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.IsNodeAiPausedAsync(userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the permissions of one AI subject.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="nodePermissionSubject">The kind of the subject.</param>
        /// <param name="accessTokenId">The access token, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(NodePermissionSettings? Settings, DateTimeOffset? UpdatedAt)?> NodeAiPermissionAsync(int userId, NodePermissionSubject nodePermissionSubject, Guid? accessTokenId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeAiPermissionAsync(userId, nodePermissionSubject, accessTokenId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Counts the queued and the running jobs and workflows AI models started.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(int Queued, int Running)?> NodeAiJobCountsAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeAiJobCountsAsync(userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Saves the permissions of one AI subject.
        /// </summary>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodePermissionSubject">The kind of the subject.</param>
        /// <param name="accessTokenId">The access token, or null.</param>
        /// <param name="tokenName">The name of the token.</param>
        /// <param name="nodePermissionSettings">The new permissions.</param>
        /// <param name="isSessionFresh">Whether the sign-in is fresh.</param>
        /// <param name="isCancelJobs">Whether to cancel the jobs of the subject.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(NodeAiOutcome Outcome, string? Error, List<Guid> NodeIds)> SetNodeAiPermissionAsync(
            NodeUser nodeUser,
            NodePermissionSubject nodePermissionSubject,
            Guid? accessTokenId,
            string? tokenName,
            NodePermissionSettings? nodePermissionSettings,
            bool isSessionFresh,
            bool isCancelJobs,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return (NodeAiOutcome.Undefined, null, []);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeAiPermissionAsync(nodeUser, nodePermissionSubject, accessTokenId, tokenName, nodePermissionSettings, isSessionFresh, isCancelJobs, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Switches all AI models of an account off or on.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="isPaused">Whether to pause.</param>
        /// <param name="isCancelJobs">Whether to cancel the jobs of the models.</param>
        /// <param name="isSessionFresh">Whether the sign-in is fresh.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(NodeAiOutcome Outcome, List<Guid> NodeIds)> SetNodeAiPauseAsync(int userId, bool isPaused, bool isCancelJobs, bool isSessionFresh, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return (NodeAiOutcome.Undefined, []);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeAiPauseAsync(userId, isPaused, isCancelJobs, isSessionFresh, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// The user\u2019s Run for a waiting job.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodeJobTarget">The target.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="packageManifest">The script.</param>
        /// <param name="nodeIds">The machines it may go to.</param>
        /// <param name="preferredNodeIds">The machines with a head start.</param>
        /// <param name="isAlways">Whether to allow the same from now on.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that gets jobs.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(NodeAiOutcome Outcome, Guid? PreferredNodeId)> ApproveNodeJobAsync(
            Guid jobId,
            NodeUser nodeUser,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            PackageManifest? packageManifest,
            IReadOnlyList<Guid>? nodeIds,
            IReadOnlyList<Guid>? preferredNodeIds,
            bool isAlways,
            int? minimumWindowsBuild,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return (NodeAiOutcome.Undefined, null);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ApproveNodeJobAsync(jobId, nodeUser, nodeJobTarget, nodeId, packageManifest, nodeIds, preferredNodeIds, isAlways, minimumWindowsBuild, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// The user\u2019s Run for a waiting workflow.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodeJobTarget">The target.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="packageManifests">The scripts of its steps.</param>
        /// <param name="nodeIds">The machines it may go to.</param>
        /// <param name="isSharedData">Whether it can write shared data.</param>
        /// <param name="isAlways">Whether to allow the same from now on.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<NodeAiOutcome> ApproveNodeWorkflowAsync(
            Guid workflowId,
            NodeUser nodeUser,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            IReadOnlyList<PackageManifest> packageManifests,
            IReadOnlyList<Guid>? nodeIds,
            bool isSharedData,
            bool isAlways,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeAiOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ApproveNodeWorkflowAsync(workflowId, nodeUser, nodeJobTarget, nodeId, packageManifests, nodeIds, isSharedData, isAlways, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// The user\u2019s Deny for a waiting job.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<NodeAiOutcome> DenyNodeJobAsync(Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeAiOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DenyNodeJobAsync(jobId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// The user\u2019s Deny for a waiting workflow.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<NodeAiOutcome> DenyNodeWorkflowAsync(Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return NodeAiOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DenyNodeWorkflowAsync(workflowId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// The minute\u2019s work of the AI permissions.
        /// </summary>
        /// <param name="userIds">Only these accounts, or null.</param>
        /// <param name="nodeAccessTokens">The active tokens, or null.</param>
        /// <param name="batchSize">The most one call handles.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(int ExpiredCount, int NoticeCount)?> SweepNodeAiAsync(IEnumerable<int>? userIds, IReadOnlyList<NodeAccessToken>? nodeAccessTokens, int batchSize, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SweepNodeAiAsync(userIds, nodeAccessTokens, batchSize, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Tells the user once that a token wanted to cancel.
        /// </summary>
        /// <param name="jobId">The job, or null.</param>
        /// <param name="workflowId">The workflow, or null.</param>
        /// <param name="tokenName">The name of the token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<bool> InsertNodeCancelRequestEventAsync(Guid? jobId, Guid? workflowId, string? tokenName, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeCancelRequestEventAsync(jobId, workflowId, tokenName, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Says which action a run with this target is.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="nodeJobTarget">The target.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<NodePermissionAction?> NodeRunPermissionActionAsync(int userId, NodeJobTarget nodeJobTarget, Guid? nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeRunPermissionActionAsync(userId, nodeJobTarget, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads who created a job or a workflow of the account, for the rules of a cancel.
        /// </summary>
        /// <param name="id">The job or the workflow.</param>
        /// <param name="userId">The account.</param>
        /// <param name="isWorkflow">Whether it is a workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<(NodeJobCreator CreatedBy, Guid? AccessTokenId, string? PackageName, PackageTrust PackageTrust, Guid? NodeId)?> NodeCancelSubjectAsync(Guid id, int userId, bool isWorkflow, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeCancelSubjectAsync(id, userId, isWorkflow, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Says whether a workflow may write shared data as far as the AI permissions go.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<bool> IsNodeWorkflowSharedDataAllowedAsync(Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.IsNodeWorkflowSharedDataAllowedAsync(workflowId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the manifests of the scripts of a workflow.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the database function returns.</returns>
        public async Task<List<PackageManifest>?> NodeWorkflowPackageManifestsAsync(Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.NodeWorkflowPackageManifestsAsync(workflowId, commandTimeout, cancellationToken);
        }
    }
}
