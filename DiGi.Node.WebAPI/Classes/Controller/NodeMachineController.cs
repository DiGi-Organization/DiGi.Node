using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
    /// A machine removing itself (<c>node/nodes</c>, 04 §2.6): signed by its key over a fresh challenge, and needing no session, so the uninstaller can call it after the tray has ended.
    /// <para>The removal is the one of 04 §2.3: the machine is revoked, every grant on it ends and the jobs that name it are cancelled. Its next request gets 401.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/nodes")]
    public class NodeMachineController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSessionChallengeStore nodeSessionChallengeStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMachineController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSessionChallengeStore">The challenges the server handed out.</param>
        public NodeMachineController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeSessionChallengeStore nodeSessionChallengeStore)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSessionChallengeStore = nodeSessionChallengeStore;
        }

        /// <summary>
        /// Removes the machine that sends the request (04 §2.6). A repeat answers 200: the removal is idempotent.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeSelfRemoveRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 for an invalid body; 401 for a missing or wrong signature or challenge; 404 for a machine that is gone; 503 when the database does not answer.</returns>
        [HttpPost("self/remove", Name = $"{nameof(NodeMachineController)}_{nameof(SelfRemoveAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> SelfRemoveAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeSelfRemoveRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeSelfRemoveRequest nodeSelfRemoveRequest = new(jsonObject_Request);
            if (nodeSelfRemoveRequest.NodeId == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "nodeId is required.");
            }

            if (string.IsNullOrWhiteSpace(nodeSelfRemoveRequest.Challenge) || string.IsNullOrWhiteSpace(nodeSelfRemoveRequest.Signature))
            {
                // The challenge and the signature are credentials, not input: without them there is no key to
                // trust (04 §1, 04 §2.6).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The removal must carry a challenge and its signature.");
            }

            Guid? challengeNodeId = nodeSessionChallengeStore.Take(nodeSelfRemoveRequest.Challenge);
            if (challengeNodeId is null || challengeNodeId.Value != nodeSelfRemoveRequest.NodeId)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The challenge is wrong, used or expired.");
            }

            DiGi.Node.PostgreSQL.Classes.NodeKeyResult? nodeKeyResult = await nodePostgreSQLConverter.NodeKeyAsync(nodeSelfRemoveRequest.NodeId, cancellationToken: cancellationToken);
            if (nodeKeyResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
            }

            byte[]? bytes = DiGi.Node.Query.RemovalSignatureBytes(nodeSelfRemoveRequest.NodeId, nodeSelfRemoveRequest.Challenge);
            if (!DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PublicKey, bytes, nodeSelfRemoveRequest.Signature) && !DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PendingPublicKey, bytes, nodeSelfRemoveRequest.Signature))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The signature does not prove the key of this machine.");
            }

            bool? revoked = await nodePostgreSQLConverter.RevokeNodeAsync(nodeSelfRemoveRequest.NodeId, NodeEventType.NodeRemoved, NodeEventSeverity.Security, NodeEventActor.Node, NodeJobReason.NodeDeleted, cancellationToken: cancellationToken);
            if (revoked is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!revoked.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
            }

            return Content(Core.Convert.ToSystem_String(new NodeIdResult(nodeSelfRemoveRequest.NodeId))!, "application/json");
        }
    }
}
