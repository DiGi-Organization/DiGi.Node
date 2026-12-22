using DiGi.Node.Classes;
using DiGi.Node.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The releases of DiGi Node (<c>node/releases</c>). Anonymous: the download page reads it before anybody signs in.
    /// <para>Releases are not published through a route; the deployment copies the signed files to the releases folder. What a tray trusts is their signature, not this server. The kill switch does not apply here, because it guards the routes under <c>node/user/</c> and the machines.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/releases")]
    public class NodeReleaseController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReleaseController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        public NodeReleaseController(NodeServiceState nodeServiceState)
        {
            this.nodeServiceState = nodeServiceState;
        }

        /// <summary>
        /// Returns the current installer: version, date, size, SHA-256 and file name.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeRelease"/>; 404 when nothing is published; 503 when the description cannot be read.</returns>
        [HttpGet("current", Name = $"{nameof(NodeReleaseController)}_{nameof(CurrentAsync)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public Task<IActionResult> CurrentAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string? directory = Query.ReleasesDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ReleasesDirectory);
            if (directory is null || !System.IO.File.Exists(Path.Combine(directory, Constants.FileName.NodeRelease)))
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            if (Create.NodeRelease(directory) is not NodeRelease nodeRelease)
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.ReleaseUnreadable, retryAfterSeconds: Constants.Default.RetryAfterSeconds));
            }

            return Task.FromResult<IActionResult>(Content(Core.Convert.ToSystem_String(nodeRelease)!, "application/json"));
        }

        /// <summary>
        /// Returns the list of server keys with the signature of a release key. The tray checks the signature and the serial.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeSignedContent"/>; 404 when no list is published; 503 when it cannot be read.</returns>
        [HttpGet("keys", Name = $"{nameof(NodeReleaseController)}_{nameof(KeysAsync)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public Task<IActionResult> KeysAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string? directory = Query.ReleasesDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ReleasesDirectory);
            if (directory is null || !System.IO.File.Exists(Path.Combine(directory, Constants.FileName.KeyList)))
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            if (Create.KeyListSignedContent(directory) is not NodeSignedContent nodeSignedContent)
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.ReleaseUnreadable, retryAfterSeconds: Constants.Default.RetryAfterSeconds));
            }

            Response.Headers.CacheControl = "no-cache";

            return Task.FromResult<IActionResult>(Content(Core.Convert.ToSystem_String(nodeSignedContent)!, "application/json"));
        }

        /// <summary>
        /// Returns a file of a release: the signed index, the installer or an update package. A part of it can be asked for with <c>Range</c>, so a broken download goes on where it stopped.
        /// </summary>
        /// <param name="fileName">The name of the file; only the names of <see cref="DiGi.Node.Query.IsReleaseFileName"/> are served.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 or 206 with the file; 404 for another name or a file that is not published; 503 while the file cannot be opened.</returns>
        [HttpGet("{fileName}", Name = $"{nameof(NodeReleaseController)}_{nameof(FileAsync)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status206PartialContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public Task<IActionResult> FileAsync([FromRoute] string? fileName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string? directory = Query.ReleasesDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ReleasesDirectory);
            if (directory is null || !DiGi.Node.Query.IsReleaseFileName(fileName))
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            string path = Path.Combine(directory, fileName!);
            FileStream fileStream;
            try
            {
                // A release can replace the file while somebody downloads it.
                fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {File} could not be opened ({Error}).", nameof(NodeReleaseController), fileName!, exception.GetType().Name);
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.ReleaseUnreadable, retryAfterSeconds: Constants.Default.RetryAfterSeconds));
            }

            // A package never changes under its name, because the name holds the version. The index and the installer do.
            Response.Headers.CacheControl = fileName!.EndsWith(".nupkg", StringComparison.Ordinal) ? "public, max-age=31536000, immutable" : "no-cache";
            Response.Headers.XContentTypeOptions = "nosniff";

            DateTimeOffset lastModified = System.IO.File.GetLastWriteTimeUtc(path);
            EntityTagHeaderValue entityTagHeaderValue = new($"\"{lastModified.Ticks:x}-{fileStream.Length:x}\"");
            string contentType = fileName == ReleaseFileName.Index ? "application/json" : "application/octet-stream";

            // The name makes it an attachment, so a browser saves the file and never shows it.
            return Task.FromResult<IActionResult>(File(fileStream, contentType, fileName, lastModified, entityTagHeaderValue, true));
        }
    }
}
