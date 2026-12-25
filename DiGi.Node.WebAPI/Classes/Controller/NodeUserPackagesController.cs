using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The read routes about the scripts a signed-in account can run (<c>node/user/packages</c>, 04 §6): the list with parameter schema and requirements, and for one script every machine that could run it.
    /// <para>Both accept a session or a personal access token of the scope <c>node.read</c> (04 §6.1).</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/packages")]
    public class NodeUserPackagesController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSettingCache nodeSettingCache;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly TimeProvider timeProvider;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserPackagesController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSettingCache">The settings for everybody, kept in memory.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, which count as hearing from a machine.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="accessTokenValidator">The personal access tokens; null on a host without the user extension.</param>
        public NodeUserPackagesController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeSettingCache nodeSettingCache,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            TimeProvider timeProvider,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null,
            DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSettingCache = nodeSettingCache;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.timeProvider = timeProvider;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.accessTokenValidator = accessTokenValidator;
        }

        /// <summary>
        /// Lists the scripts the caller can run: the system ones and the caller's own, without disabled versions, each with its manifest (parameter schema, capabilities, requirements).
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodePackagesResult"/>; 401 without a session or a <c>node.read</c> token; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserPackagesController)}_{nameof(GetAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see the scripts.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<NodePackage>? nodePackages = await nodePostgreSQLConverter.NodePackagesAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodePackages is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(new NodePackagesResult(nodePackages))!, "application/json");
        }

        /// <summary>
        /// For one script, every machine the caller can use with a fit verdict and its reasons, in the server's ranking (10 §4.1): a machine that does not fit comes last.
        /// </summary>
        /// <param name="id">The script.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeMachineFitsResult"/>; 401 without a session or a <c>node.read</c> token; 404 for a script the caller cannot run; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("{id:guid}/fit", Name = $"{nameof(NodeUserPackagesController)}_{nameof(GetFitAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetFitAsync(Guid id, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your machines.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodePackage is null || nodePackage.DisabledAt is not null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such script.");
            }

            List<NodeSettingResult>? nodeSettingResults = await nodeSettingCache.NodeSettingResultsAsync(nodePostgreSQLConverter, cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeUserMachineResults is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);
            PackageManifest? packageManifest = nodePackage.Manifest;

            List<NodeMachineFit> nodeMachineFits = [.. nodeUserMachineResults
                .Where(x => x.IsNodePackageAllowed(packageManifest))
                .Select(x =>
                {
                    NodeStatus nodeStatus = DiGi.Node.Query.NodeStatus(x.Node, x.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(x.Node.Id), dateTimeOffset);
                    return (Machine: x, Status: nodeStatus, Fit: x.NodeFitResult(packageManifest));
                })
                .OrderBy(x => DiGi.Node.Query.NodeRankKey(x.Fit.NodeFit, x.Status, x.Machine.IsDefault, x.Machine.Role == NodeAccessRole.Owner, x.Machine.QueuedJobs, x.Machine.Node.Specification?.Benchmark?.MultiThread))
                .Select(x => new NodeMachineFit(x.Machine.Node.Id, x.Machine.NodeMachineName(), x.Status, x.Fit))];

            return Content(Core.Convert.ToSystem_String(new NodeMachineFitsResult(nodeMachineFits))!, "application/json");
        }

        /// <summary>
        /// Resolves the caller from a session or a token of the scope <c>node.read</c>, failing closed (04 §6.1).
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is no such credential; null when the account or the validity of its session cannot be read, or there is no user extension to ask.</returns>
        private async Task<NodeUserResult?> UserAsync(CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return null;
            }

            (string? email, _, bool isUnavailable) = await Query.UserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers.Authorization, DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, cancellationToken);
            if (isUnavailable)
            {
                return null;
            }

            if (email is null)
            {
                return new NodeUserResult((NodeUser?)null);
            }

            return await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
        }
    }
}
