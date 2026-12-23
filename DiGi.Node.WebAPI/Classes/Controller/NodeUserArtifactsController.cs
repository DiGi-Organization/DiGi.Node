using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The artifacts of a signed-in account (<c>node/user/artifacts</c>, 18 §5.6): upload, download and keep.
    /// <para>They accept a user session only; every token is refused, for the download too (04 §6.1). An artifact of another account is answered 404, as one that does not exist.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/artifacts")]
    public class NodeUserArtifactsController : NodeArtifactsControllerBase
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeServerStepQueue nodeServerStepQueue;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserArtifactsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        /// <param name="nodeServerStepQueue">Where the check of an upload waits for its turn.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        public NodeUserArtifactsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeArtifactDisk nodeArtifactDisk,
            TimeProvider timeProvider,
            NodeServerStepQueue nodeServerStepQueue,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null)
            : base(nodeServiceState, nodePostgreSQLConverter, nodeArtifactDisk, timeProvider)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
        }

        /// <summary>
        /// Starts an upload: a DiGi object of the types of <see cref="Constants.ServerUpload"/> or a file of its media types (<c>server.upload</c>, 18 §7).
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeArtifactUploadRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeArtifactUploadResult"/>; 400 for a request that is not allowed; 401 without a session; 409 <c>QuotaExceeded</c>; 429 with too many unfinished uploads; 503 when the service is off, short of space (<c>StorageFull</c>) or the database does not answer.</returns>
        [HttpPost("uploads", Name = $"{nameof(NodeUserArtifactsController)}_{nameof(StartAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(64 * 1024)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> StartAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await UserAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            if (UploadRequest(jsonObject, out string? message) is not NodeArtifactUploadRequest nodeArtifactUploadRequest)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message);
            }

            if (nodeArtifactUploadRequest.OutputName is not null || (nodeArtifactUploadRequest.Kind == NodeArtifactKind.File && !Constants.ServerUpload.MediaTypes.Contains(nodeArtifactUploadRequest.MediaType, StringComparer.OrdinalIgnoreCase)))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "A file of this media type cannot be uploaded.");
            }

            return await StartUploadAsync(nodeArtifactUploadRequest, nodeUser.UserId, null, cancellationToken);
        }

        /// <summary>
        /// Takes one part of an upload: the raw bytes of one complete gzip stream of at most 64 MiB. Parts may come in any order, and a part sent again replaces the first.
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="number">The number of the part, from 1.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>204 when the part is kept; 400 when it is no complete gzip stream; 401 without a session; 404 for an unknown upload; 409 when it is committed or the quota is reached; 413 over a limit; 429 when the unfinished uploads are too large together; 503 as for the start.</returns>
        [HttpPut("uploads/{uploadId:guid}/parts/{number}", Name = $"{nameof(NodeUserArtifactsController)}_{nameof(PartAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.ArtifactPartBytes)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PartAsync([FromRoute] Guid uploadId, [FromRoute] string? number, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await UserAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            return await ReceivePartAsync(uploadId, number, nodeUser.UserId, null, cancellationToken);
        }

        /// <summary>
        /// Ends an upload: checks the whole content against the promised id and the allowed types and makes the artifact usable. No object is made for the check.
        /// <para>The check is the server step <c>server.upload</c>, so it waits for its turn and goes on when the caller leaves (18 §7). Whoever gets 202 asks again and gets the same answer.</para>
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeArtifactResult"/>, also when it is asked again; 202 with a <see cref="NodeArtifactUploadResult"/> and <c>Retry-After</c> while it still waits or runs; 400 when the content is refused, which deletes the upload; 401 without a session; 404 for an unknown upload; 409 when a part is missing; 429 when too many server steps of the account wait; 503 as for the start.</returns>
        [HttpPost("uploads/{uploadId:guid}/commit", Name = $"{nameof(NodeUserArtifactsController)}_{nameof(CommitAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> CommitAsync([FromRoute] Guid uploadId, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await UserAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            if (nodeServerStepQueue.Find(uploadId.ToString("N"), nodeUser.UserId) is not NodeServerStepItem nodeServerStepItem)
            {
                (IActionResult? answer, _, _, _) = await CommitAnswerAsync(uploadId, nodeUser.UserId, null, cancellationToken);
                if (answer is not null)
                {
                    return answer;
                }

                List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
                if (nodeSettingResults is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                }

                NodeServerStepItem nodeServerStepItem_New = new(nodeUser.UserId, uploadId, x => CommitUploadAsync(uploadId, nodeUser.UserId, null, _ => (Constants.ServerUpload.TypeNames, Query.ServerUploadTypeNames()), x));
                if (nodeServerStepQueue.Enqueue(nodeServerStepItem_New, nodeSettingResults.First(x => x.Key == "steps.maxWaiting").Value) is not NodeServerStepItem nodeServerStepItem_Waiting)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many uploads and server steps of this account wait already. Try again later.", retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                }

                nodeServerStepItem = nodeServerStepItem_Waiting;
            }

            Task<IActionResult?> task = nodeServerStepItem.Completion.Task;
            if (await Task.WhenAny(task, Task.Delay(nodeServerStepQueue.AnswerTimeout, cancellationToken)) != task)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Response.Headers.RetryAfter = Constants.Default.RetryAfterSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
                return new ContentResult() { StatusCode = StatusCodes.Status202Accepted, ContentType = "application/json", Content = Core.Convert.ToSystem_String(new NodeArtifactUploadResult(uploadId)) };
            }

            nodeServerStepQueue.Forget(nodeServerStepItem);
            return (await task)!;
        }

        /// <summary>
        /// Downloads an artifact of the caller as a gzip file. A part of it can be asked for with <c>Range</c>.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 or 206 with the file; 401 without a session; 404 for an artifact the caller has no reference for, whether or not it exists; 410 when the file is gone from the server; 503 when the service is off or cannot read it.</returns>
        [HttpGet("{sha256}", Name = $"{nameof(NodeUserArtifactsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status206PartialContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status410Gone)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromRoute] string? sha256, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await UserAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            return Download(await NodePostgreSQLConverter.NodeArtifactFileAsync(sha256, nodeUser.UserId, cancellationToken: cancellationToken));
        }

        /// <summary>
        /// Keeps an artifact of the caller beyond its retention, or releases it (18 §4.3).
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="jsonObject">A <see cref="NodeArtifactPinRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>204 when it is done; 400 for another body; 401 without a session; 404 for an artifact the caller has no reference for; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("{sha256}/pin", Name = $"{nameof(NodeUserArtifactsController)}_{nameof(PinAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(64 * 1024)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PinAsync([FromRoute] string? sha256, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await UserAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            if (!Request.HasJsonContentType() || Query.RequestJsonObject(jsonObject, typeof(NodeArtifactPinRequest)) is not JsonObject jsonObject_Request || !jsonObject_Request.ContainsKey(nameof(NodeArtifactPinRequest.Pinned)))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON and say whether the artifact is kept.");
            }

            return await NodePostgreSQLConverter.PinNodeArtifactAsync(sha256, nodeUser.UserId, new NodeArtifactPinRequest(jsonObject_Request).Pinned, cancellationToken: cancellationToken) switch
            {
                true => NoContent(),
                false => Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such artifact."),
                _ => Unavailable(DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable),
            };
        }

        /// <summary>
        /// Resolves the caller from the user session alone and asks whether the service is on.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The account, or the answer to send instead.</returns>
        private async Task<(NodeUser? NodeUser, IActionResult? Refusal)> UserAsync(CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return (null, Unavailable(DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable));
            }

            (string? email, bool isUnavailable) = await Query.SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            NodeUserResult? nodeUserResult = isUnavailable ? null : email is null ? new NodeUserResult((NodeUser?)null) : await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
            if (nodeUserResult is null)
            {
                return (null, Unavailable(DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable));
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to use artifacts."));
            }

            IActionResult? refusal = await NodeServiceState.NodeServiceErrorAsync(NodePostgreSQLConverter, cancellationToken);
            return refusal is null ? (nodeUser, null) : (null, refusal);
        }
    }
}
