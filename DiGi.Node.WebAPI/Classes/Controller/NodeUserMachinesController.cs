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
    /// The read routes about the machines of a signed-in account (<c>node/user/nodes</c>, 04 §6): the list with the derived status, and for one machine the scripts that can run on it.
    /// <para>Both accept a session or a personal access token of the scope <c>node.read</c> (04 §6.1). A member of a shared machine sees only what 15 §7 allows.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/nodes")]
    public class NodeUserMachinesController : DiGi.WebAPI.Classes.WebAPIController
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
        /// Initializes a new instance of the <see cref="NodeUserMachinesController"/> class.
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
        public NodeUserMachinesController(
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
        /// Lists the machines the caller owns and those shared with the caller (04 §6): the derived status, for an owner the live load (§3.5), the caller's role and default choice.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeOverviewsResult"/>; 401 without a session or a <c>node.read</c> token; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserMachinesController)}_{nameof(GetAsync)}")]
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your machines.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<NodeSettingResult>? nodeSettingResults = await nodeSettingCache.NodeSettingResultsAsync(nodePostgreSQLConverter, cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeUserMachineResults is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);

            List<NodeOverview> nodeOverviews = nodeUserMachineResults.ConvertAll(x => x.NodeOverview(DiGi.Node.Query.NodeStatus(x.Node, x.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(x.Node.Id), dateTimeOffset)));

            return Content(Core.Convert.ToSystem_String(new NodeOverviewsResult(nodeOverviews))!, "application/json");
        }

        /// <summary>
        /// For one machine, every script the caller can run with a verdict whether it fits (04 §6): the machine's "Can run" list.
        /// </summary>
        /// <param name="id">The machine.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodePackageFitsResult"/>; 401 without a session or a <c>node.read</c> token; 404 for a machine the caller has no grant on; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("{id:guid}/fit", Name = $"{nameof(NodeUserMachinesController)}_{nameof(GetFitAsync)}")]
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

            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            List<NodePackage>? nodePackages = await nodePostgreSQLConverter.NodePackagesAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeUserMachineResults is null || nodePackages is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            NodeUserMachineResult? nodeUserMachineResult = nodeUserMachineResults.Find(x => x.Node.Id == id);
            if (nodeUserMachineResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
            }

            List<NodePackageFit> nodePackageFits = [.. nodePackages
                .Where(x => nodeUserMachineResult.IsNodePackageAllowed(x.Manifest))
                .Select(x => new NodePackageFit(x.Id, x.Manifest?.Name, x.Manifest?.Version, nodeUserMachineResult.NodeFitResult(x.Manifest)))];

            return Content(Core.Convert.ToSystem_String(new NodePackageFitsResult(nodePackageFits))!, "application/json");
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
