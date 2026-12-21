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
    /// The start of a pairing and the poll for its result (<c>node/pairings</c>), modelled on the OAuth 2.0 Device Authorization Grant (04 §2). Anonymous: an unpaired tray holds no credential yet.
    /// <para>The kill switch does not refuse the poll of a pairing already started - a machine keeps its identity while the service is off - but no new pairing starts (D36).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/pairings")]
    public class NodePairingController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodePairingLimiter nodePairingLimiter;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodePairingLimiter">The counters of the pairing limits.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodePairingController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodePairingLimiter nodePairingLimiter, TimeProvider timeProvider)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodePairingLimiter = nodePairingLimiter;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Starts a pairing: the tray reports its machine and public key and receives the two codes it trades with the user (04 §2).
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodePairingRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodePairingResult"/>; 400 for an invalid body; 409 when the key is another machine's; 413 over the body limit; 429 over a pairing limit; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodePairingController)}_{nameof(StartAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> StartAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodePairingRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodePairingRequest nodePairingRequest = new(jsonObject_Request);

            string? machineName = nodePairingRequest.MachineName;
            if (string.IsNullOrWhiteSpace(machineName) || machineName.Length > 100 || Query.HasControlCharacters(machineName))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "machineName must hold 1 to 100 characters without control characters.");
            }

            if (nodePairingRequest.OsVersion?.Length > 200 || nodePairingRequest.AppVersion?.Length > 200)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "osVersion and appVersion must not exceed 200 characters.");
            }

            if (nodePairingRequest.KeyKind is not (DiGi.Node.Enums.NodeKeyKind.Software or DiGi.Node.Enums.NodeKeyKind.Tpm))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "keyKind must say where the key is kept.");
            }

            if (string.IsNullOrWhiteSpace(nodePairingRequest.PublicKey) || !Query.IsNodePublicKeyValid(nodePairingRequest.PublicKey))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "publicKey must be a Base64 SubjectPublicKeyInfo ECDSA P-256 key.");
            }

            if (!nodePairingLimiter.TryStartPairing(nodePairingLimiter.ClientAddress(HttpContext), out bool serverLimitReached))
            {
                if (serverLimitReached)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the pairing budget of all addresses is used up.", nameof(NodePairingController));

                    // D92: the Security alarm of the operator, written in the background so that the refusal is as quick as before and cannot fail.
                    nodeServiceState.RaiseAlarm(
                        DiGi.Node.Constants.AlarmKey.PairingBudget,
                        DiGi.Node.Enums.NodeEventSeverity.Security,
                        new JsonObject { ["alarm"] = "the pairing budget of all addresses is used up", ["step"] = "pairing" });
                }

                return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many pairings were started. Try again later.", retryAfterSeconds: 3600);
            }

            // The budget is free again (or this is the first start of the process): the alarm of an earlier refusal is over. Once, in the background.
            if (nodePairingLimiter.TryEndServerLimit())
            {
                nodeServiceState.CloseAlarm(DiGi.Node.Constants.AlarmKey.PairingBudget);
            }

            string? requestIpCountry = Query.IpCountry(Request);

            // Stored in one spelling: the same key written with spaces in it must still collide on the unique index.
            string publicKey = System.Convert.ToBase64String(System.Convert.FromBase64String(nodePairingRequest.PublicKey));

            for (int attempt = 0; attempt < 3; attempt++)
            {
                string deviceCode = Create.DeviceCode();
                string userCode = Create.UserCode();
                NodePairing nodePairing = new(
                    Query.DeviceCodeHash(deviceCode),
                    userCode,
                    machineName,
                    nodePairingRequest.OsVersion,
                    nodePairingRequest.AppVersion,
                    nodePairingRequest.Hardware,
                    requestIpCountry,
                    publicKey,
                    nodePairingRequest.KeyKind,
                    timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.PairingCode,
                    null,
                    null,
                    null,
                    null,
                    null);

                bool? inserted = await nodePostgreSQLConverter.InsertNodePairingAsync(nodePairing, cancellationToken: cancellationToken);
                if (inserted is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                }

                if (inserted.Value)
                {
                    return Content(Core.Convert.ToSystem_String(new NodePairingResult(deviceCode, Query.UserCodeText(userCode), DiGi.Node.Constants.Default.PairingVerificationUri, (int)DiGi.Node.Constants.Duration.PairingCode.TotalSeconds, (int)DiGi.Node.Constants.Duration.PairingPoll.TotalSeconds))!, "application/json");
                }

                // A generated code or hash that already exists: draw new ones rather than answer a server error.
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no unused pairing codes could be drawn.", nameof(NodePairingController));
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        /// <summary>
        /// The tray's poll for the result of its pairing, signed by the key it registered (04 §2.1 rule 4). No secret is issued: the answer is only the machine id, so a repeat within two minutes of the first answer answers the same.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodePairingTokenRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 with <c>authorization_pending</c>, <c>slow_down</c> or <c>expired_token</c>; 401 for a wrong signature.</returns>
        [HttpPost("token", Name = $"{nameof(NodePairingController)}_{nameof(TokenAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> TokenAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodePairingTokenRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodePairingTokenRequest nodePairingTokenRequest = new(jsonObject_Request);

            string? deviceCodeHash = Query.DeviceCodeHash(nodePairingTokenRequest.DeviceCode);
            if (deviceCodeHash is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "deviceCode is required.");
            }

            if (string.IsNullOrWhiteSpace(nodePairingTokenRequest.Signature))
            {
                // The signature is a credential, not input: without one there is no key to trust (04 §1).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The pairing must be signed by the key it registered.");
            }

            NodePairing? nodePairing = await nodePostgreSQLConverter.NodePairingByDeviceCodeAsync(deviceCodeHash, cancellationToken: cancellationToken);
            if (nodePairing is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.ExpiredToken, "The pairing is no longer valid.");
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            // The ten minutes are the time to approve. An approved pairing has its machine already, so only the
            // two minutes after the first answer and the first session end it (04 §2.1 rule 4).
            if (nodePairing.NodeId is null && nodePairing.ExpiresAt is DateTimeOffset expiresAt && expiresAt <= dateTimeOffset)
            {
                await nodePostgreSQLConverter.DeleteNodePairingAsync(deviceCodeHash, cancellationToken: cancellationToken);
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.ExpiredToken, "The pairing is no longer valid.");
            }

            // Proof of possession first: nobody answers anything about a pairing whose key cannot sign its device code.
            if (!DiGi.Node.Query.IsNodeSignatureValid(nodePairing.PublicKey, DiGi.Node.Query.PairingSignatureBytes(nodePairingTokenRequest.DeviceCode), nodePairingTokenRequest.Signature))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The signature does not prove the key of this pairing.");
            }

            TimeSpan? wait = nodePairingLimiter.RecordPoll(deviceCodeHash);
            if (wait is not null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.SlowDown, "Poll less often.");
            }

            if (nodePairing.NodeId is not Guid nodeId || nodePairing.ApprovedUserId is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.AuthorizationPending, "The pairing was not approved yet.");
            }

            if (nodePairing.TokenIssuedAt is DateTimeOffset tokenIssuedAt && dateTimeOffset - tokenIssuedAt > DiGi.Node.Constants.Duration.PairingRepeat)
            {
                // The answer was given more than two minutes ago and the tray never came back for a session: the
                // device code goes, so a later holder of it gets nothing (04 §2.1 rule 4).
                await nodePostgreSQLConverter.DeleteNodePairingAsync(deviceCodeHash, cancellationToken: cancellationToken);
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.ExpiredToken, "The pairing is no longer valid.");
            }

            await nodePostgreSQLConverter.SetNodePairingTokenIssuedAsync(deviceCodeHash, cancellationToken: cancellationToken);
            return Content(Core.Convert.ToSystem_String(new NodeIdResult(nodeId))!, "application/json");
        }
    }
}
