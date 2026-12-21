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
    /// The packages a machine downloads (<c>node/packages</c>, 04 §4): the ZIP and its signed manifest.
    /// <para>Only a package referenced by a job this machine holds a lease on is served - anything else answers 404. The bytes are immutable: <c>Cache-Control: private, immutable</c> (D13), <c>ETag</c> the package's SHA-256 and <c>Accept-Ranges: bytes</c>, so an interrupted download continues (16 §8.4).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/packages")]
    public class NodePackagesController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackagesController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        public NodePackagesController(NodePostgreSQLConverter nodePostgreSQLConverter)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
        }

        /// <summary>
        /// Downloads the ZIP of a package (04 §4), resumable through <c>Range</c>.
        /// </summary>
        /// <param name="sha256">The SHA-256 of the package ZIP, lowercase hexadecimal.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 or 206 with the bytes; 304 when the caller's copy is current; 401 without a session; 404 without a live lease on a job that uses the package.</returns>
        [HttpGet("{sha256}", Name = $"{nameof(NodePackagesController)}_{nameof(ContentAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status206PartialContent)]
        [ProducesResponseType(StatusCodes.Status304NotModified)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status416RangeNotSatisfiable)]
        public async Task<IActionResult> ContentAsync(string sha256, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
            // A pending key, or a key past its rotation, opens only the rotation routes (D2), as on the job routes.
            if (nodeSessionIdentity is null || nodeSessionIdentity.IsPendingKey || Query.IsNodeKeyRotationDue(nodeSessionIdentity.Node))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageForNodeBySha256Async(sha256, nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken);
            if (nodePackage is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such package for this machine.");
            }

            byte[]? bytes = await nodePostgreSQLConverter.NodePackageContentAsync(nodePackage.Id, cancellationToken: cancellationToken);
            if (bytes is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such package for this machine.");
            }

            Response.Headers.ETag = $"\"{sha256}\"";
            Response.Headers.CacheControl = "private, immutable";
            Response.Headers.AcceptRanges = "bytes";

            if (Request.Headers.IfNoneMatch.ToString().Contains($"\"{sha256}\"", StringComparison.Ordinal))
            {
                return StatusCode(StatusCodes.Status304NotModified);
            }

            // An interrupted download continues: a Range of the same immutable bytes is answered with 206 and
            // the part asked for. MVC's File(...) always answers 200, so the part is written by hand.
            if (Query.HttpRange(Request.Headers.Range.ToString(), bytes.LongLength) is not (long offset, long length))
            {
                Response.Headers.ContentRange = $"bytes */{bytes.LongLength}";
                return StatusCode(StatusCodes.Status416RangeNotSatisfiable);
            }

            if (offset == 0 && length == bytes.LongLength)
            {
                return File(bytes, "application/zip");
            }

            Response.StatusCode = StatusCodes.Status206PartialContent;
            Response.ContentType = "application/zip";
            Response.ContentLength = length;
            Response.Headers.ContentRange = $"bytes {offset}-{offset + length - 1}/{bytes.LongLength}";
            await Response.Body.WriteAsync(bytes.AsMemory((int)offset, (int)length), cancellationToken);
            return new EmptyResult();
        }

        /// <summary>
        /// Downloads the signed manifest of a package (04 §4), verified before the ZIP is used (06 §2). The signed bytes are served as they were received (D6).
        /// </summary>
        /// <param name="sha256">The SHA-256 of the package ZIP, lowercase hexadecimal.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeSignedManifestResult"/>; 401 without a session; 404 without a live lease on a job that uses the package.</returns>
        [HttpGet("{sha256}/manifest", Name = $"{nameof(NodePackagesController)}_{nameof(ManifestAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ManifestAsync(string sha256, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
            // A pending key, or a key past its rotation, opens only the rotation routes (D2), as on the job routes.
            if (nodeSessionIdentity is null || nodeSessionIdentity.IsPendingKey || Query.IsNodeKeyRotationDue(nodeSessionIdentity.Node))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            NodeSignedManifestResult? nodeSignedManifestResult = await nodePostgreSQLConverter.NodePackageManifestAsync(sha256, nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken);
            if (nodeSignedManifestResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such package for this machine.");
            }

            return Content(Core.Convert.ToSystem_String(nodeSignedManifestResult)!, "application/json");
        }
    }
}
