using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The challenge a machine signs and the session token it receives for it (<c>node/session</c>, 04 §2.5). Anonymous until the session exists: the proof is the signature of the node key, not a token.
    /// <para>The key never leaves the machine; what travels is a fifteen-minute bearer token of which only the SHA-256 is stored. These routes keep answering while the kill switch is off, so a machine keeps its identity; the jobs routes behind the token do not (D36).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/session")]
    public class NodeSessionController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSessionChallengeStore nodeSessionChallengeStore;

        private readonly NodeSessionLimiter nodeSessionLimiter;

        private readonly IUserDirectory? userDirectory;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSessionChallengeStore">The challenges the server handed out.</param>
        /// <param name="nodeSessionLimiter">The counters of the session limits.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension, and every session is then refused.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeSessionController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeSessionChallengeStore nodeSessionChallengeStore, NodeSessionLimiter nodeSessionLimiter, IUserDirectory? userDirectory = null, TimeProvider? timeProvider = null)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSessionChallengeStore = nodeSessionChallengeStore;
            this.nodeSessionLimiter = nodeSessionLimiter;
            this.userDirectory = userDirectory;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Hands out a challenge a machine signs to open a session (04 §2.5). Each call makes a new one and several may be outstanding, so a stranger asking with a known machine id takes nothing from its tray.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeSessionChallengeRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeSessionChallengeResult"/>; 400 for an invalid body; 429 over the challenge limit.</returns>
        [HttpPost("challenge", Name = $"{nameof(NodeSessionController)}_{nameof(ChallengeAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public Task<IActionResult> ChallengeAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!Request.HasJsonContentType())
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON."));
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeSessionChallengeRequest));
            if (jsonObject_Request is null)
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request."));
            }

            NodeSessionChallengeRequest nodeSessionChallengeRequest = new(jsonObject_Request);
            if (nodeSessionChallengeRequest.NodeId == Guid.Empty)
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "nodeId is required."));
            }

            TimeSpan? wait = nodeSessionLimiter.RecordChallenge(nodeSessionLimiter.ClientAddress(HttpContext));
            if (wait is not null)
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many challenges were asked for.", retryAfterSeconds: Math.Max(1, (int)wait.Value.TotalSeconds)));
            }

            string? challenge = nodeSessionChallengeStore.Create(nodeSessionChallengeRequest.NodeId);
            return Task.FromResult<IActionResult>(Content(Core.Convert.ToSystem_String(new NodeSessionChallengeResult(challenge, (int)DiGi.Node.Constants.Duration.SessionChallenge.TotalSeconds))!, "application/json"));
        }

        /// <summary>
        /// Opens a session for a machine that signed a challenge with its key (04 §2.5): the signature covers the machine and the challenge, so it cannot be replayed on another route or machine.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeSessionRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeSessionResult"/>; 400 for an invalid body; 401 for a wrong, reused or expired challenge, a wrong signature or a machine that is gone; 429 over the session limits; 503 without the user directory or the database.</returns>
        [HttpPost("", Name = $"{nameof(NodeSessionController)}_{nameof(CreateAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> CreateAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeSessionRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeSessionRequest nodeSessionRequest = new(jsonObject_Request);
            if (nodeSessionRequest.NodeId == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "nodeId is required.");
            }

            if (string.IsNullOrWhiteSpace(nodeSessionRequest.Challenge) || string.IsNullOrWhiteSpace(nodeSessionRequest.Signature))
            {
                // The challenge and the signature are credentials, not input: without them there is no key to
                // trust (04 §1, 04 §2.6).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The session must carry a challenge and its signature.");
            }

            // The challenge goes whatever comes of the signature, so it can never be tried twice (04 §2.5).
            Guid? challengeNodeId = nodeSessionChallengeStore.Take(nodeSessionRequest.Challenge);
            if (challengeNodeId is null || challengeNodeId.Value != nodeSessionRequest.NodeId)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The challenge is wrong, used or expired.");
            }

            DiGi.Node.Classes.Node? node = await nodePostgreSQLConverter.NodeAsync(nodeSessionRequest.NodeId, cancellationToken: cancellationToken);
            if (node is null || node.RevokedAt is not null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "There is no such machine.");
            }

            // The 90-day rule: a key that has not been used for 90 days is revoked (04 §2.1 rule 6). The machine
            // is seen again only by pairing again.
            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            if ((node.LastSeenAt ?? node.CreatedAt) is DateTimeOffset lastSeenAt && lastSeenAt <= dateTimeOffset - DiGi.Node.Constants.Duration.UnusedKey)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The key of this machine has not been used for 90 days.");
            }

            // The owner check (05 §1.2): a machine whose accounts are all gone opens no session. Without the user
            // directory there is nothing to check against, and the answer is 503 rather than a guess.
            if (userDirectory is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            List<int>? ownerUserIds = await nodePostgreSQLConverter.NodeOwnerUserIdsAsync(nodeSessionRequest.NodeId, cancellationToken: cancellationToken);
            if (ownerUserIds is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            List<int>? existingUserIds = await userDirectory.ExistingUserIdsAsync(ownerUserIds, cancellationToken: cancellationToken);
            if (existingUserIds is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (existingUserIds.Count == 0)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.NodeOwnerDeleted, "The account that owns this machine no longer exists.");
            }

            DiGi.Node.PostgreSQL.Classes.NodeKeyResult? nodeKeyResult = await nodePostgreSQLConverter.NodeKeyAsync(nodeSessionRequest.NodeId, cancellationToken: cancellationToken);
            if (nodeKeyResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            // The signature is checked against the current key, or the pending one while a rotation waits (D2).
            byte[]? bytes = DiGi.Node.Query.SessionSignatureBytes(nodeSessionRequest.NodeId, nodeSessionRequest.Challenge);
            string? publicKey_Signed = DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PublicKey, bytes, nodeSessionRequest.Signature)
                ? nodeKeyResult.PublicKey
                : DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PendingPublicKey, bytes, nodeSessionRequest.Signature) ? nodeKeyResult.PendingPublicKey : null;
            if (publicKey_Signed is null)
            {
                if (nodeSessionLimiter.RecordSignatureFailure(nodeSessionRequest.NodeId))
                {
                    await nodePostgreSQLConverter.InsertNodeOwnerEventAsync(nodeSessionRequest.NodeId, NodeEventType.NodeSessionFailures, NodeEventSeverity.Warning, NodeEventActor.System, cancellationToken: cancellationToken);
                }

                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The signature does not prove the key of this machine.");
            }

            // Only a session that is actually created counts against the limits: a failed signature never locks the
            // machine, because that would let a stranger lock its owner out of it (04 §2.5).
            TimeSpan? wait = nodeSessionLimiter.RecordSession(nodeSessionRequest.NodeId);
            if (wait is not null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many sessions were opened.", retryAfterSeconds: Math.Max(1, (int)wait.Value.TotalSeconds));
            }

            string sessionToken = Create.NodeSessionToken();
            DateTimeOffset expiresAt = dateTimeOffset + DiGi.Node.Constants.Duration.Session;

            bool? inserted = await nodePostgreSQLConverter.InsertNodeSessionAsync(Query.SessionTokenHash(sessionToken), nodeSessionRequest.NodeId, DiGi.Node.Query.KeyPublicHash(publicKey_Signed), expiresAt, cancellationToken: cancellationToken);
            if (inserted is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!inserted.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            // The pairing of this machine has done its job now; the device code goes with it (04 §2.1 rule 4).
            await nodePostgreSQLConverter.DeleteNodePairingsAsync(nodeSessionRequest.NodeId, cancellationToken: cancellationToken);

            return Content(Core.Convert.ToSystem_String(new NodeSessionResult(sessionToken, (int)DiGi.Node.Constants.Duration.Session.TotalSeconds))!, "application/json");
        }
    }
}
