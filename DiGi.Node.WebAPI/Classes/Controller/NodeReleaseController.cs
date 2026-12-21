using DiGi.Node.Classes;
using DiGi.Node.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The releases of DiGi Node (<c>node/releases</c>). Anonymous: the download page reads it before anybody signs in.
    /// <para>Releases are not published through a route; the deployment copies the signed files to the releases folder. The kill switch does not apply here, because it guards the routes under <c>node/user/</c> and the machines.</para>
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

            string? releasesDirectory = nodeServiceState.NodeConfiguration.ReleasesDirectory;
            if (string.IsNullOrWhiteSpace(releasesDirectory))
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            string directory = Path.GetFullPath(releasesDirectory, nodeServiceState.Directory is string directory_Extension ? Path.GetFullPath(directory_Extension) : Directory.GetCurrentDirectory());
            if (!System.IO.File.Exists(Path.Combine(directory, Constants.FileName.NodeRelease)))
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            if (Create.NodeRelease(directory) is not NodeRelease nodeRelease)
            {
                return Task.FromResult<IActionResult>(Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.ReleaseUnreadable, retryAfterSeconds: Constants.Default.RetryAfterSeconds));
            }

            return Task.FromResult<IActionResult>(Content(Core.Convert.ToSystem_String(nodeRelease)!, "application/json"));
        }
    }
}
