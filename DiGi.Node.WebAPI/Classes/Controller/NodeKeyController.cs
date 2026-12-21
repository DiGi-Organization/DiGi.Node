using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The two-phase rotation of a node key (<c>node/key</c>, 04 §2.1 rule 6, D37): the old key and the new one together sign the registration of the new one as pending, and a session opened by the pending key confirms it and ends the old one.
    /// <para>These are the only routes a session of a key older than 30 days may call, and the only route a pending key's session may call is <c>rotate/confirm</c> (D2). Each request carries its own signature over a fresh challenge, so a copied session token cannot replace the key of a machine.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/key")]
    public class NodeKeyController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSessionChallengeStore nodeSessionChallengeStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeKeyController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSessionChallengeStore">The challenges the server handed out.</param>
        public NodeKeyController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeSessionChallengeStore nodeSessionChallengeStore)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSessionChallengeStore = nodeSessionChallengeStore;
        }

        /// <summary>
        /// Registers a new key of a machine as pending, signed by the old key and the new one (04 §2.6). A repeat with the same key answers 200 and a new call replaces the pending one, so a pending rotation never blocks the next; unconfirmed, the old key stays valid for seven days.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeKeyRotateRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 for an invalid body; 401 for a missing or wrong signature, challenge or session; 409 when the key is another machine's; 503 when the database does not answer.</returns>
        [HttpPost("rotate", Name = $"{nameof(NodeKeyController)}_{nameof(RotateAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> RotateAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeSessionIdentity? nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (nodeSessionIdentity.IsPendingKey)
            {
                // A pending key's session opens only its own confirmation (D2).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "A pending key may only confirm its rotation.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeKeyRotateRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeKeyRotateRequest nodeKeyRotateRequest = new(jsonObject_Request);
            if (string.IsNullOrWhiteSpace(nodeKeyRotateRequest.NewPublicKey) || !Query.IsNodePublicKeyValid(nodeKeyRotateRequest.NewPublicKey))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "newPublicKey must be a Base64 SubjectPublicKeyInfo ECDSA P-256 key.");
            }

            if (nodeKeyRotateRequest.NewKeyKind is not (DiGi.Node.Enums.NodeKeyKind.Software or DiGi.Node.Enums.NodeKeyKind.Tpm))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "newKeyKind must say where the key is kept.");
            }

            if (string.IsNullOrWhiteSpace(nodeKeyRotateRequest.Challenge) || string.IsNullOrWhiteSpace(nodeKeyRotateRequest.OldKeySignature) || string.IsNullOrWhiteSpace(nodeKeyRotateRequest.NewKeySignature))
            {
                // The challenge and the signatures are credentials, not input: without them there is no key to
                // trust (04 §1, 04 §2.6).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The rotation must carry a challenge and the signatures of both keys.");
            }

            Guid nodeId = nodeSessionIdentity.Node.Id;
            Guid? challengeNodeId = nodeSessionChallengeStore.Take(nodeKeyRotateRequest.Challenge);
            if (challengeNodeId is null || challengeNodeId.Value != nodeId)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The challenge is wrong, used or expired.");
            }

            DiGi.Node.PostgreSQL.Classes.NodeKeyResult? nodeKeyResult = await nodePostgreSQLConverter.NodeKeyAsync(nodeId, cancellationToken: cancellationToken);
            if (nodeKeyResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            // A "new" key that is the current one would only restart the 30-day clock of the rotation (D37). The keys are
            // compared as bytes, so another spelling of the same key is still the same key.
            byte[] bytes_NewPublicKey = System.Convert.FromBase64String(nodeKeyRotateRequest.NewPublicKey);
            if (nodeKeyResult.PublicKey is not null && System.Convert.FromBase64String(nodeKeyResult.PublicKey).AsSpan().SequenceEqual(bytes_NewPublicKey))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "newPublicKey must differ from the current key.");
            }

            byte[]? bytes = DiGi.Node.Query.KeyRotationSignatureBytes(nodeId, nodeKeyRotateRequest.Challenge, nodeKeyRotateRequest.NewPublicKey);
            if (!DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PublicKey, bytes, nodeKeyRotateRequest.OldKeySignature) || !DiGi.Node.Query.IsNodeSignatureValid(nodeKeyRotateRequest.NewPublicKey, bytes, nodeKeyRotateRequest.NewKeySignature))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The rotation must be signed by the old key and the new one.");
            }

            bool? registered = await nodePostgreSQLConverter.SetNodePendingKeyAsync(nodeId, System.Convert.ToBase64String(bytes_NewPublicKey), nodeKeyRotateRequest.NewKeyKind, nodeKeyResult.PublicKey, cancellationToken: cancellationToken);
            if (registered is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!registered.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The key is another machine's, the current key has changed, or this machine is gone.");
            }

            return Content(Core.Convert.ToSystem_String(new NodeIdResult(nodeId))!, "application/json");
        }

        /// <summary>
        /// Ends the rotation: a session opened by the pending key confirms it, the pending key becomes the key of the machine and the sessions of the old key go (04 §2.1 rule 6, D2). The tray then deletes its old key.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 401 when the session is not the pending key's; 409 when the pending key lapsed or was replaced; 503 when the database does not answer.</returns>
        [HttpPost("rotate/confirm", Name = $"{nameof(NodeKeyController)}_{nameof(ConfirmAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ConfirmAsync(CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeSessionIdentity? nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!nodeSessionIdentity.IsPendingKey)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "Only the pending key may confirm its rotation.");
            }

            DiGi.Node.PostgreSQL.Classes.NodeKeyResult? nodeKeyResult = await nodePostgreSQLConverter.NodeKeyAsync(nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken);
            // Only the key that opened this session is promoted: a rotation registered after it replaced that key, and
            // whoever holds this session has not proved the new one.
            if (nodeKeyResult?.PendingPublicKey is null || DiGi.Node.Query.KeyPublicHash(nodeKeyResult.PendingPublicKey) != nodeSessionIdentity.KeyPublicHash)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The pending key lapsed or was replaced.");
            }

            bool? confirmed = await nodePostgreSQLConverter.ConfirmNodeKeyAsync(nodeSessionIdentity.Node.Id, nodeKeyResult.PendingPublicKey, cancellationToken: cancellationToken);
            if (confirmed is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!confirmed.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The pending key lapsed or was replaced.");
            }

            return Content(Core.Convert.ToSystem_String(new NodeIdResult(nodeSessionIdentity.Node.Id))!, "application/json");
        }
    }
}
