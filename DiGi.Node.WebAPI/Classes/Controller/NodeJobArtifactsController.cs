using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The files of a job (<c>node/jobs/{id}/artifacts</c>, 18 §5.6): it downloads its inputs and uploads its declared outputs, and nothing else.
    /// <para>They accept the token of the job (04 §4.2), never the session of a machine or of a user. The uploads take a delivery token too, for a job that finished while its lease was gone. The kill switch does not stop them, because a job that runs may finish.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/jobs/{id:guid}/artifacts")]
    public class NodeJobArtifactsController : NodeArtifactsControllerBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobArtifactsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        public NodeJobArtifactsController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeArtifactDisk nodeArtifactDisk, TimeProvider timeProvider)
            : base(nodeServiceState, nodePostgreSQLConverter, nodeArtifactDisk, timeProvider)
        {
        }

        /// <summary>
        /// Downloads an input of the job as a gzip file. A part of it can be asked for with <c>Range</c>. Only the job token counts here, not a delivery token.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 or 206 with the file; 401 without a token of this job; 404 for an artifact that is no input of it, whether or not it exists; 410 when the file is gone from the server; 503 when it cannot be read.</returns>
        [HttpGet("{sha256}", Name = $"{nameof(NodeJobArtifactsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status206PartialContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status410Gone)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromRoute] Guid id, [FromRoute] string? sha256, CancellationToken cancellationToken = default)
        {
            if (await JobAsync(id, false, cancellationToken) is not NodeArtifactJob nodeArtifactJob)
            {
                return Unauthorized_Job();
            }

            return Download(await NodePostgreSQLConverter.NodeJobArtifactFileAsync(sha256, nodeArtifactJob.JobId, cancellationToken: cancellationToken));
        }

        /// <summary>
        /// Starts the upload of an output of the job, named as in the manifest of its package.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">A <see cref="NodeArtifactUploadRequest"/> with its <c>OutputName</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeArtifactUploadResult"/>; 400 for an output the package does not declare, or another kind or media type; 401 without a token of this job; 409 <c>QuotaExceeded</c>; 429 with too many unfinished uploads; 503 when the server is short of space (<c>StorageFull</c>) or the database does not answer.</returns>
        [HttpPost("uploads", Name = $"{nameof(NodeJobArtifactsController)}_{nameof(StartAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(64 * 1024)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> StartAsync([FromRoute] Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (await JobAsync(id, true, cancellationToken) is not NodeArtifactJob nodeArtifactJob)
            {
                return Unauthorized_Job();
            }

            if (UploadRequest(jsonObject, out string? message) is not NodeArtifactUploadRequest nodeArtifactUploadRequest)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message);
            }

            PackagePort? packagePort = Output(nodeArtifactJob, nodeArtifactUploadRequest.OutputName);
            if (packagePort is null || packagePort.Kind != nodeArtifactUploadRequest.Kind || (packagePort.Kind == NodeArtifactKind.File && packagePort.MediaTypes?.Contains(nodeArtifactUploadRequest.MediaType!, StringComparer.OrdinalIgnoreCase) != true))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The package declares no such output.");
            }

            return await StartUploadAsync(nodeArtifactUploadRequest, nodeArtifactJob.UserId, nodeArtifactJob, cancellationToken);
        }

        /// <summary>
        /// Takes one part of an output: the raw bytes of one complete gzip stream of at most 64 MiB. Parts may come in any order, and a part sent again replaces the first.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="uploadId">The upload.</param>
        /// <param name="number">The number of the part, from 1.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>204 when the part is kept; 400 when it is no complete gzip stream; 401 without a token of this job; 404 for an upload of another claim; 409 when it is committed, the quota is reached or the outputs are larger than the package says (<c>OutputLimitExceeded</c>); 413 over a limit; 429 when the unfinished uploads are too large together; 503 as for the start.</returns>
        [HttpPut("uploads/{uploadId:guid}/parts/{number}", Name = $"{nameof(NodeJobArtifactsController)}_{nameof(PartAsync)}")]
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
        public async Task<IActionResult> PartAsync([FromRoute] Guid id, [FromRoute] Guid uploadId, [FromRoute] string? number, CancellationToken cancellationToken = default)
        {
            if (await JobAsync(id, true, cancellationToken) is not NodeArtifactJob nodeArtifactJob)
            {
                return Unauthorized_Job();
            }

            return await ReceivePartAsync(uploadId, number, nodeArtifactJob.UserId, nodeArtifactJob, cancellationToken);
        }

        /// <summary>
        /// Ends the upload of an output: checks the whole content against the promised id, the types of the declared output and the type list of the package. No object is made and no package is loaded for the check.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="uploadId">The upload.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeArtifactResult"/>, also when it is asked again; 400 when the content is refused, which deletes the upload; 401 without a token of this job; 404 for an upload of another claim; 409 when a part is missing; 503 as for the start.</returns>
        [HttpPost("uploads/{uploadId:guid}/commit", Name = $"{nameof(NodeJobArtifactsController)}_{nameof(CommitAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> CommitAsync([FromRoute] Guid id, [FromRoute] Guid uploadId, CancellationToken cancellationToken = default)
        {
            if (await JobAsync(id, true, cancellationToken) is not NodeArtifactJob nodeArtifactJob)
            {
                return Unauthorized_Job();
            }

            return await CommitUploadAsync(uploadId, nodeArtifactJob.UserId, nodeArtifactJob, x => (Output(nodeArtifactJob, x.OutputName)?.Types, nodeArtifactJob.PackageManifest?.TypeNames), cancellationToken);
        }

        private static PackagePort? Output(NodeArtifactJob nodeArtifactJob, string? outputName)
        {
            return outputName is null ? null : nodeArtifactJob.PackageManifest?.Outputs?.Find(x => string.Equals(x.Name, outputName, StringComparison.Ordinal));
        }

        private static NodeErrorContentResult Unauthorized_Job()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No token of this job.");
        }

        private async Task<NodeArtifactJob?> JobAsync(Guid id, bool isDeliveryAllowed, CancellationToken cancellationToken)
        {
            const string prefix = "Bearer " + DiGi.Node.Constants.TokenPrefix.Job;

            string authorization = Request.Headers.Authorization.ToString();
            return authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? await NodePostgreSQLConverter.NodeArtifactJobAsync(id, Query.JobTokenHash(authorization["Bearer ".Length..].Trim()), isDeliveryAllowed, cancellationToken: cancellationToken)
                : null;
        }
    }
}
