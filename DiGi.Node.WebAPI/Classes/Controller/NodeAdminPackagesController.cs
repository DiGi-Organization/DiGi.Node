using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The packages of the service for the operator: their list (<c>GET node/admin/packages</c>, 04, operator routes, D92), the publishing of system packages (<c>POST node/admin/packages</c>, 06 §7) and the withdrawal of a package (<c>POST node/admin/packages/{id}/disable</c>).
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The key is not what makes a package trusted: the route checks the signature of a release key over the exact bytes of <c>manifest.json</c>, every file hash and every path, so a stolen operator key uploads nothing a machine would run.</para>
    /// </summary>
    [ApiController]
    [NodeAdminKey]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin/packages")]
    public class NodeAdminPackagesController : DiGi.WebAPI.Classes.WebAPIController
    {
        // The ZIP of a system package as Base64, plus room for the signature and the JSON around it.
        private const long RequestBytesMaximum = (long)DiGi.Node.Constants.Limit.SystemPackageBytes / 3 * 4 + 64 * 1024;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminPackagesController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes and the release keys.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeAdminPackagesController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeAdminConfiguration nodeAdminConfiguration, TimeProvider timeProvider)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Lists every package: the system packages and those of accounts, the withdrawn ones too, ordered by name and then the newest first. Each carries its id, name, version, SHA-256, trust, owner, time of publishing and the times it was withdrawn and stopped, and nothing of the package itself.
        /// </summary>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminPackagesResult"/>; 401 without the operator key; 503 when the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeAdminPackagesController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            List<NodeAdminPackage>? nodeAdminPackages = await nodePostgreSQLConverter.NodeAdminPackagesAsync(cancellationToken: cancellationToken);
            return nodeAdminPackages is null
                ? Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds)
                : Content(Core.Convert.ToSystem_String(new NodeAdminPackagesResult(nodeAdminPackages))!, "application/json");
        }

        /// <summary>
        /// Publishes a system package: the ZIP, as Base64, and the signature of a release key over the bytes of its <c>manifest.json</c> exactly as they lie in the ZIP (D6). The route checks the size (50 MiB), the signature against the release keys of <c>NodeAdmin.json</c>, the manifest and its canonical form, every file path, size and SHA-256, the runtime API and the capabilities, and stores the ZIP under its SHA-256 with the received manifest bytes.
        /// <para>The same ZIP again answers 200 with the package it already is. A name and version that exist with another ZIP answer 409. Without release keys in the configuration every package is refused.</para>
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodePackagePublishRequest"/>.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodePackagePublishResult"/>; 400 for an invalid body, a signature that no release key made, or a package that breaks a rule (the message names it); 401 without the operator key; 409 for a name and version that exist with other content; 413 for a package over 50 MiB; 503 when the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeAdminPackagesController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(RequestBytesMaximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PostAsync([FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            // The content is read from the body itself and not copied by the request check, which would hold it three times over.
            string? content = jsonObject?[nameof(NodePackagePublishRequest.Content)] is JsonValue jsonValue && jsonValue.TryGetValue(out string? text) ? text : null;
            JsonObject? jsonObject_Signature = jsonObject?[nameof(NodePackagePublishRequest.Signature)] as JsonObject;
            JsonObject? jsonObject_SignatureRequest = jsonObject_Signature is null ? null : Query.RequestJsonObject(jsonObject_Signature, typeof(PackageSignature));
            if (string.IsNullOrWhiteSpace(content) || jsonObject_SignatureRequest is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The body must hold {nameof(NodePackagePublishRequest.Signature)} and {nameof(NodePackagePublishRequest.Content)} (the package as Base64).");
            }

            PackageSignature packageSignature = new(jsonObject_SignatureRequest);

            if (content.Length > RequestBytesMaximum)
            {
                return TooLarge();
            }

            byte[] bytes_Package;
            try
            {
                bytes_Package = System.Convert.FromBase64String(content);
            }
            catch (FormatException)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nameof(NodePackagePublishRequest.Content)} is not Base64.");
            }

            if (bytes_Package.Length > DiGi.Node.Constants.Limit.SystemPackageBytes)
            {
                return TooLarge();
            }

            using MemoryStream memoryStream = new(bytes_Package, false);

            byte[]? bytes_Manifest = Query.PackageManifestBytes(memoryStream);
            if (bytes_Manifest is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The package has no readable {DiGi.Node.Constants.FileName.Manifest}.");
            }

            // Which key signed it is told apart from what else is wrong with the package.
            List<PackageKey> packageKeys = nodeAdminConfiguration.ReleaseKeys ?? [];
            if (!packageKeys.Any(x => x.IsSignatureValid(bytes_Manifest, packageSignature)))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a package was refused, no release key made its signature.", nameof(NodeAdminPackagesController));
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "The signature is not valid, or its key is not a release key of this service.");
            }

            PackageVerificationResult packageVerificationResult = DiGi.Node.Query.PackageVerificationResult(bytes_Manifest, packageSignature, memoryStream, packageKeys, null, Constants.Default.RuntimeApiMaximum, timeProvider.GetUtcNow());
            if (!packageVerificationResult.Verified || packageVerificationResult.PackageManifest is not PackageManifest packageManifest)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a package was refused: {Message}", nameof(NodeAdminPackagesController), packageVerificationResult.Message ?? string.Empty);
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, packageVerificationResult.Message);
            }

            if (DiGi.Node.Query.IsServerStepName(packageManifest.Name))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"Names that begin with {DiGi.Node.Constants.ServerStep.Prefix} belong to the steps of the server.");
            }

            string sha256 = System.Convert.ToHexStringLower(SHA256.HashData(bytes_Package));
            byte[] signature = System.Convert.FromBase64String(packageSignature.Value!);

            Guid id = Guid.NewGuid();
            NodeInsertOutcome nodeInsertOutcome = await nodePostgreSQLConverter.InsertNodePackageAsync(id, packageManifest, sha256, signature, packageSignature.Algorithm, bytes_Package, null, null, NodePackageCreator.Pipeline, null, bytes_Manifest, cancellationToken: cancellationToken);

            switch (nodeInsertOutcome)
            {
                case NodeInsertOutcome.Inserted:
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: package {Name} {Version} is published, {Sha256}.", nameof(NodeAdminPackagesController), packageManifest.Name ?? string.Empty, packageManifest.Version ?? string.Empty, sha256);
                    return Content(Core.Convert.ToSystem_String(new NodePackagePublishResult(id, sha256))!, "application/json");

                case NodeInsertOutcome.Repeated:
                    // The same ZIP again is the same package.
                    Guid? id_Stored = await nodePostgreSQLConverter.NodePackageIdBySha256Async(sha256, cancellationToken: cancellationToken);
                    return id_Stored is Guid id_Existing
                        ? Content(Core.Convert.ToSystem_String(new NodePackagePublishResult(id_Existing, sha256))!, "application/json")
                        : Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);

                case NodeInsertOutcome.Conflict:
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: package {Name} {Version} exists with other content, a package of {Sha256} was refused.", nameof(NodeAdminPackagesController), packageManifest.Name ?? string.Empty, packageManifest.Version ?? string.Empty, sha256);
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "A package with this name and version exists with other content.");

                case NodeInsertOutcome.Invalid:
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The package cannot be stored.");

                default:
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }
        }

        /// <summary>
        /// Withdraws a package (05, the table <c>node.package</c>): it can no longer be queued or claimed and its waiting jobs are cancelled by the next pass of the sweep, while its running jobs still finish. <c>POST node/admin/packages/{id}/stop</c> is the other way, which ends them too.
        /// <para>A package that is already withdrawn answers 200.</para>
        /// </summary>
        /// <param name="id">The package.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeReasonRequest"/>.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminActionResult"/> that counts no job, because none is ended here; 400 without a usable reason; 401 without the operator key; 404 for no such package; 503 when the database does not answer.</returns>
        [HttpPost("{id:guid}/disable", Name = $"{nameof(NodeAdminPackagesController)}_{nameof(DisableAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> DisableAsync([FromRoute] Guid id, [FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            string? reason = Query.NodeAdminReasonOfRequest(jsonObject);
            if (reason is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nameof(NodeReasonRequest.Reason)} is required, at most {Constants.Default.ReasonMaximumLength} characters, without control characters.");
            }

            NodeTransitionOutcome nodeTransitionOutcome = await nodePostgreSQLConverter.DisableNodePackageAsync(id, reason, cancellationToken: cancellationToken);
            return nodeTransitionOutcome switch
            {
                NodeTransitionOutcome.Done or NodeTransitionOutcome.Repeated => Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(0, 0))!, "application/json"),
                NodeTransitionOutcome.NotFound => Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such package."),
                _ => Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds),
            };
        }

        /// <summary>
        /// Answers a request without a valid operator key. The key that was sent is never logged.
        /// </summary>
        /// <returns>A 401.</returns>
        private NodeErrorContentResult Denied()
        {
            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminPackagesController));
            return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
        }

        /// <summary>
        /// Answers a package over the size of a system package.
        /// </summary>
        /// <returns>A 413.</returns>
        private static NodeErrorContentResult TooLarge()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, $"A system package is at most {DiGi.Node.Constants.Limit.SystemPackageBytes / (1024 * 1024)} MiB.");
        }
    }
}
