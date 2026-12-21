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
    /// The consent a machine gives for the jobs of other accounts (<c>node/access</c>, 04 §2.6, 15 §3.1): the machine replaces its own consent with a request its key signed over a fresh challenge.
    /// <para>Consent can be withdrawn without a signature - a heartbeat with <c>acceptSharedJobs: false</c> turns sharing off at once - but it can only be given signed. A stolen owner session or a copied session token cannot produce this signature.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/access")]
    public class NodeAccessController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSessionChallengeStore nodeSessionChallengeStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSessionChallengeStore">The challenges the server handed out.</param>
        public NodeAccessController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeSessionChallengeStore nodeSessionChallengeStore)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSessionChallengeStore = nodeSessionChallengeStore;
        }

        /// <summary>
        /// Replaces the consent of the machine: whether it takes other accounts' jobs and which accounts its person approved at it (04 §2.6).
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeConsentRequest"/> (D1); its <c>Consent</c> is the JSON text of a <see cref="NodeConsent"/> exactly as signed.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 for an invalid body; 401 for a missing or wrong signature, challenge or session; 404 for a machine that is gone; 503 when the database does not answer.</returns>
        [HttpPut("approved", Name = $"{nameof(NodeAccessController)}_{nameof(ApprovedAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ApprovedAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "A pending key may only confirm its rotation.");
            }

            if (Query.IsNodeKeyRotationDue(nodeSessionIdentity.Node))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "A key older than 30 days may only rotate.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeConsentRequest), nameof(NodeConsentRequest.Consent));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeConsentRequest nodeConsentRequest = new(jsonObject_Request);
            if (string.IsNullOrWhiteSpace(nodeConsentRequest.Consent))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "consent is required.");
            }

            if (string.IsNullOrWhiteSpace(nodeConsentRequest.Challenge) || string.IsNullOrWhiteSpace(nodeConsentRequest.Signature))
            {
                // The challenge and the signature are credentials, not input: without them there is no key to
                // trust (04 §1, 04 §2.6).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The consent must carry a challenge and its signature.");
            }

            Guid nodeId = nodeSessionIdentity.Node.Id;
            Guid? challengeNodeId = nodeSessionChallengeStore.Take(nodeConsentRequest.Challenge);
            if (challengeNodeId is null || challengeNodeId.Value != nodeId)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The challenge is wrong, used or expired.");
            }

            DiGi.Node.PostgreSQL.Classes.NodeKeyResult? nodeKeyResult = await nodePostgreSQLConverter.NodeKeyAsync(nodeId, cancellationToken: cancellationToken);
            if (nodeKeyResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            byte[]? bytes = DiGi.Node.Query.ConsentSignatureBytes(nodeId, nodeConsentRequest.Challenge, nodeConsentRequest.Consent);
            if (!DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PublicKey, bytes, nodeConsentRequest.Signature) && !DiGi.Node.Query.IsNodeSignatureValid(nodeKeyResult.PendingPublicKey, bytes, nodeConsentRequest.Signature))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The signature does not prove the key of this machine.");
            }

            JsonNode? jsonNode_Consent = null;
            try
            {
                jsonNode_Consent = JsonNode.Parse(nodeConsentRequest.Consent);
            }
            catch (System.Text.Json.JsonException)
            {
                // Refused below, like any text that is not a consent.
            }

            // The signed text is input like the body around it, so it is rebuilt against its own contract.
            if (jsonNode_Consent is not JsonObject jsonObject_ConsentText || Query.RequestJsonObject(jsonObject_ConsentText, typeof(NodeConsent)) is not JsonObject jsonObject_Consent)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "consent must be the JSON text of a NodeConsent.");
            }

            NodeConsent nodeConsent = new(jsonObject_Consent);

            bool? stored = await nodePostgreSQLConverter.SetNodeConsentAsync(nodeId, nodeConsent, cancellationToken: cancellationToken);
            if (stored is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!stored.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
            }

            return Content(Core.Convert.ToSystem_String(new NodeIdResult(nodeId))!, "application/json");
        }
    }
}
