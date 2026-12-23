using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What the artifact routes of a user and those of a job have in common (18 §4.2, §5.6): the upload in parts, its commit and the download. Who may call them, and what may be uploaded, is decided by the two controllers.
    /// </summary>
    public abstract class NodeArtifactsControllerBase : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeArtifactDisk nodeArtifactDisk;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactsControllerBase"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="timeProvider">The clock.</param>
        protected NodeArtifactsControllerBase(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeArtifactDisk nodeArtifactDisk, TimeProvider timeProvider)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeArtifactDisk = nodeArtifactDisk;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Gets the settings of the running service.
        /// </summary>
        protected NodeServiceState NodeServiceState => nodeServiceState;

        /// <summary>
        /// Gets the database of the service.
        /// </summary>
        protected NodePostgreSQLConverter NodePostgreSQLConverter => nodePostgreSQLConverter;

        /// <summary>
        /// Reads the request that starts an upload and checks what both kinds of upload ask of it.
        /// </summary>
        /// <param name="jsonObject">The body as it arrived.</param>
        /// <param name="message">The rule it breaks, or null.</param>
        /// <returns>The request, or null when it breaks a rule.</returns>
        protected NodeArtifactUploadRequest? UploadRequest(JsonObject? jsonObject, out string? message)
        {
            message = null;
            if (!Request.HasJsonContentType() || Query.RequestJsonObject(jsonObject, typeof(NodeArtifactUploadRequest)) is not JsonObject jsonObject_Request)
            {
                message = "The body must be JSON with the kind and the SHA-256 of the artifact.";
                return null;
            }

            NodeArtifactUploadRequest result = new(jsonObject_Request);
            if (result.Kind is not (NodeArtifactKind.Object or NodeArtifactKind.File) || !DiGi.Node.Query.IsSha256(result.Sha256))
            {
                message = "The kind or the SHA-256 is missing or not allowed.";
            }
            else if (result.FileName is not null && !DiGi.Node.Query.IsArtifactFileName(result.FileName))
            {
                message = "The file name is not allowed.";
            }
            else if (result.Kind == NodeArtifactKind.File ? !DiGi.Node.Query.IsMediaType(result.MediaType) : result.MediaType is not null)
            {
                message = "A file needs a media type, and objects have none.";
            }

            return message is null ? result : null;
        }

        /// <summary>
        /// Starts an upload.
        /// </summary>
        /// <param name="nodeArtifactUploadRequest">The checked request.</param>
        /// <param name="userId">The account the upload counts for.</param>
        /// <param name="nodeArtifactJob">The job whose output it is, or null for an upload of the user.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeArtifactUploadResult"/>, or the refusal.</returns>
        protected async Task<IActionResult> StartUploadAsync(NodeArtifactUploadRequest nodeArtifactUploadRequest, int userId, NodeArtifactJob? nodeArtifactJob, CancellationToken cancellationToken)
        {
            (string? directory, long quotaBytes, _, IActionResult? refusal) = await StorageAsync(userId, nodeArtifactJob is not null, cancellationToken);
            if (refusal is not null || directory is null)
            {
                return refusal ?? Unavailable();
            }

            NodeArtifactUpload nodeArtifactUpload = new(
                Guid.NewGuid(),
                userId,
                nodeArtifactJob?.JobId,
                nodeArtifactJob?.ClaimId,
                nodeArtifactJob is null ? null : nodeArtifactUploadRequest.OutputName,
                nodeArtifactUploadRequest.MediaType,
                nodeArtifactUploadRequest.FileName,
                nodeArtifactUploadRequest.Kind,
                nodeArtifactUploadRequest.Sha256!,
                [],
                false);

            NodeArtifactOutcome nodeArtifactOutcome = await nodePostgreSQLConverter.InsertNodeArtifactUploadAsync(nodeArtifactUpload, quotaBytes, nodeArtifactJob?.WorkflowId is not null, cancellationToken: cancellationToken);
            return Refusal(nodeArtifactOutcome) ?? Content(Core.Convert.ToSystem_String(new NodeArtifactUploadResult(nodeArtifactUpload.Id))!, "application/json");
        }

        /// <summary>
        /// Receives one part of an upload.
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="number">The number of the part, as text of the route.</param>
        /// <param name="userId">The account of the upload.</param>
        /// <param name="nodeArtifactJob">The job whose output it is, or null for an upload of the user.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>204 when the part is kept, or the refusal.</returns>
        protected async Task<IActionResult> ReceivePartAsync(Guid uploadId, string? number, int userId, NodeArtifactJob? nodeArtifactJob, CancellationToken cancellationToken)
        {
            if (!int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out int number_Part) || number_Part is < 1 or > DiGi.Node.Constants.Limit.ArtifactParts)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The number of the part is not allowed.");
            }

            if (Request.ContentLength > DiGi.Node.Constants.Limit.ArtifactPartBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The part is larger than allowed.");
            }

            (string? directory, long quotaBytes, _, IActionResult? refusal) = await StorageAsync(userId, nodeArtifactJob is not null, cancellationToken);
            if (refusal is not null || directory is null)
            {
                return refusal ?? Unavailable();
            }

            if (await nodePostgreSQLConverter.NodeArtifactUploadAsync(uploadId, userId, nodeArtifactJob?.ClaimId, cancellationToken: cancellationToken) is not NodeArtifactUpload nodeArtifactUpload)
            {
                return Refusal(NodeArtifactOutcome.NotFound)!;
            }

            if (nodeArtifactUpload.IsCommitted)
            {
                return Refusal(NodeArtifactOutcome.Conflict)!;
            }

            // What is left of the limits of the whole artifact; the part this one replaces does not count.
            long storedBytes = nodeArtifactUpload.Parts.Where(x => x.Number != number_Part).Sum(x => x.StoredBytes);
            long contentBytes = nodeArtifactUpload.Parts.Where(x => x.Number != number_Part).Sum(x => x.ContentBytes);

            string directory_Upload = Query.ArtifactUploadDirectory(directory, uploadId);
            string path_Temporary = Path.Combine(directory_Upload, $"{number_Part.ToString(CultureInfo.InvariantCulture)}.{Guid.NewGuid():N}.tmp");
            try
            {
                Directory.CreateDirectory(directory_Upload);
                NodeArtifactPartReceipt nodeArtifactPartReceipt = await Request.Body.ReceiveNodeArtifactPartAsync(
                    path_Temporary,
                    number_Part,
                    Math.Min(DiGi.Node.Constants.Limit.ArtifactPartBytes, DiGi.Node.Constants.Limit.ArtifactStoredBytes - storedBytes),
                    DiGi.Node.Constants.Limit.ArtifactContentBytes - contentBytes,
                    cancellationToken);
                if (nodeArtifactPartReceipt.NodeArtifactPart is not NodeArtifactPart nodeArtifactPart)
                {
                    return nodeArtifactPartReceipt.IsTooLarge
                        ? Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, nodeArtifactPartReceipt.Message)
                        : Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, nodeArtifactPartReceipt.Message);
                }

                NodeArtifactOutcome nodeArtifactOutcome = await nodePostgreSQLConverter.SetNodeArtifactPartAsync(
                    uploadId,
                    userId,
                    nodeArtifactJob?.ClaimId,
                    nodeArtifactPart,
                    () => System.IO.File.Move(path_Temporary, PartPath(directory_Upload, number_Part), true),
                    quotaBytes,
                    nodeArtifactJob?.WorkflowId is not null,
                    OutputBytes(nodeArtifactJob),
                    cancellationToken: cancellationToken);
                return Refusal(nodeArtifactOutcome) ?? NoContent();
            }
            catch (BadHttpRequestException badHttpRequestException)
            {
                // The body broke off or is larger than the server takes.
                return badHttpRequestException.StatusCode == StatusCodes.Status413PayloadTooLarge
                    ? Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The part is larger than allowed.")
                    : Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The part did not arrive in full.");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: a part of upload {UploadId} could not be stored", GetType().Name, uploadId);
                return Unavailable();
            }
            finally
            {
                TryDelete(path_Temporary);
            }
        }

        /// <summary>
        /// Gives the answer to a commit as far as it needs no look at the content.
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="userId">The account of the upload.</param>
        /// <param name="nodeArtifactJob">The job whose output it is, or null for an upload of the user.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer, or null with the upload, the folder of the artifacts and the settings when the content has to be checked.</returns>
        protected async Task<(IActionResult? Answer, NodeArtifactUpload? NodeArtifactUpload, string Directory, List<NodeSettingResult>? NodeSettingResults)> CommitAnswerAsync(Guid uploadId, int userId, NodeArtifactJob? nodeArtifactJob, CancellationToken cancellationToken)
        {
            (string? directory, _, List<NodeSettingResult>? nodeSettingResults, IActionResult? refusal) = await StorageAsync(userId, nodeArtifactJob is not null, cancellationToken);
            if (refusal is not null || directory is null)
            {
                return (refusal ?? Unavailable(), null, string.Empty, null);
            }

            if (await nodePostgreSQLConverter.NodeArtifactUploadAsync(uploadId, userId, nodeArtifactJob?.ClaimId, cancellationToken: cancellationToken) is not NodeArtifactUpload nodeArtifactUpload)
            {
                return (Refusal(NodeArtifactOutcome.NotFound)!, null, directory, null);
            }

            if (nodeArtifactUpload.IsCommitted)
            {
                // The answer to the first commit was lost on the way.
                NodeArtifactResult? nodeArtifactResult = await nodePostgreSQLConverter.NodeArtifactResultAsync(nodeArtifactUpload.Sha256, cancellationToken: cancellationToken);
                return (nodeArtifactResult is null ? Refusal(NodeArtifactOutcome.NotFound)! : Content(Core.Convert.ToSystem_String(nodeArtifactResult)!, "application/json"), null, directory, null);
            }

            if (nodeArtifactUpload.Parts.Count == 0 || nodeArtifactUpload.Parts[^1].Number != nodeArtifactUpload.Parts.Count)
            {
                return (Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "A part is missing."), null, directory, null);
            }

            return (null, nodeArtifactUpload, directory, nodeSettingResults);
        }

        /// <summary>
        /// Checks the whole content of an upload and makes the artifact visible. It reads nothing of the request, so it may also run after it.
        /// </summary>
        /// <param name="uploadId">The upload.</param>
        /// <param name="userId">The account of the upload.</param>
        /// <param name="nodeArtifactJob">The job whose output it is, or null for an upload of the user.</param>
        /// <param name="func_TypeNames">Gives the types the elements of this upload may have and the types that may stand inside them.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeArtifactResult"/>, or the refusal. An upload whose content is refused is deleted.</returns>
        protected async Task<IActionResult> CommitUploadAsync(Guid uploadId, int userId, NodeArtifactJob? nodeArtifactJob, Func<NodeArtifactUpload, (IEnumerable<string>? TypeNames, IEnumerable<string>? TypeNames_Closure)> func_TypeNames, CancellationToken cancellationToken)
        {
            (IActionResult? answer, NodeArtifactUpload? nodeArtifactUpload, string directory, List<NodeSettingResult>? nodeSettingResults) = await CommitAnswerAsync(uploadId, userId, nodeArtifactJob, cancellationToken);
            if (nodeArtifactUpload is null)
            {
                return answer!;
            }

            string directory_Upload = Query.ArtifactUploadDirectory(directory, uploadId);
            string path_Joined = Path.Combine(directory_Upload, $"joined.{Guid.NewGuid():N}.tmp");
            try
            {
                (string storedSha256, long storedBytes) = await Modify.JoinNodeArtifactPartsAsync(nodeArtifactUpload.Parts.Select(x => PartPath(directory_Upload, x.Number)), path_Joined, cancellationToken);

                (IEnumerable<string>? typeNames, IEnumerable<string>? typeNames_Closure) = func_TypeNames(nodeArtifactUpload);

                // On the threads of the server step for an upload of a user (18 §7), else on those of every request.
                NodeArtifactContentResult nodeArtifactContentResult = await Task.Factory.StartNew(
                    () =>
                    {
                        using FileStream fileStream = new(path_Joined, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.SequentialScan);
                        using GZipStream gZipStream = new(fileStream, CompressionMode.Decompress);
                        return DiGi.Node.Query.NodeArtifactContentResult(gZipStream, nodeArtifactUpload.Kind, typeNames, typeNames_Closure, cancellationToken: cancellationToken);
                    },
                    cancellationToken,
                    TaskCreationOptions.DenyChildAttach,
                    TaskScheduler.Current);

                string? message = nodeArtifactContentResult.Message ?? (string.Equals(nodeArtifactContentResult.Sha256, nodeArtifactUpload.Sha256, StringComparison.Ordinal) ? null : "The content does not have the promised SHA-256");
                if (message is not null)
                {
                    await nodePostgreSQLConverter.DeleteNodeArtifactUploadAsync(uploadId, cancellationToken: cancellationToken);
                    Modify.DeleteNodeArtifactUploadDirectory(directory, uploadId);
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message + ".");
                }

                string path = Query.ArtifactPath(directory, nodeArtifactUpload.Sha256)!;
                Guid? workflowId = nodeArtifactJob?.WorkflowId;
                NodeArtifactRole nodeArtifactRole = nodeArtifactJob is null ? NodeArtifactRole.Input : workflowId is null ? NodeArtifactRole.Output : NodeArtifactRole.Intermediate;

                NodeArtifactCommitResult nodeArtifactCommitResult = await nodePostgreSQLConverter.CommitNodeArtifactUploadAsync(
                    uploadId,
                    userId,
                    nodeArtifactJob?.ClaimId,
                    nodeArtifactContentResult,
                    storedSha256,
                    storedBytes,
                    hasRow =>
                    {
                        if (hasRow && System.IO.File.Exists(path))
                        {
                            return false;
                        }

                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        System.IO.File.Move(path_Joined, path, true);
                        return true;
                    },
                    nodeArtifactRole,
                    workflowId,
                    workflowId is null ? timeProvider.GetUtcNow().AddDays(Setting(nodeSettingResults, "retention.outputDays", 90)) : null,
                    cancellationToken: cancellationToken);

                if (nodeArtifactCommitResult.NodeArtifact is not NodeArtifactResult nodeArtifactResult)
                {
                    return Refusal(nodeArtifactCommitResult.Outcome) ?? Unavailable();
                }

                Modify.DeleteNodeArtifactUploadDirectory(directory, uploadId);
                return Content(Core.Convert.ToSystem_String(nodeArtifactResult)!, "application/json");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Also when another commit of the same upload was faster; the next try then gets its answer.
                Serilog.Modify.Log(exception, "{Type}: upload {UploadId} could not be committed", GetType().Name, uploadId);
                return Unavailable();
            }
            finally
            {
                TryDelete(path_Joined);
            }
        }

        /// <summary>
        /// Gives the stored file of an artifact, or the part a <c>Range</c> asks for. It is a gzip file, whatever the artifact is.
        /// </summary>
        /// <param name="nodeArtifactFile">The artifact the caller may read, or null.</param>
        /// <returns>200 or 206 with the file; 404 for null; 410 when the file is gone from the disk; 503 when it cannot be opened or no folder is configured.</returns>
        protected IActionResult Download(NodeArtifactFile? nodeArtifactFile)
        {
            if (nodeArtifactFile is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such artifact.");
            }

            if (Query.ArtifactPath(Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory), nodeArtifactFile.Sha256) is not string path)
            {
                return Unavailable();
            }

            FileStream fileStream;
            try
            {
                fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the file of artifact {Sha256} is gone.", GetType().Name, nodeArtifactFile.Sha256);
                return Create.NodeErrorContentResult(StatusCodes.Status410Gone, DiGi.Node.Constants.NodeErrorCode.FileMissing, "The file is no longer available.");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the file of artifact {Sha256} could not be opened", GetType().Name, nodeArtifactFile.Sha256);
                return Unavailable();
            }

            Response.Headers.CacheControl = "private, no-cache";
            Response.Headers.XContentTypeOptions = "nosniff";

            // The name makes it an attachment, so a browser saves the file and never shows it.
            return File(fileStream, "application/gzip", (nodeArtifactFile.FileName ?? nodeArtifactFile.Sha256) + ".gz", null, new EntityTagHeaderValue($"\"{nodeArtifactFile.StoredSha256}\""), true);
        }

        /// <summary>
        /// Answers that the database or the folder of the artifacts does not answer now.
        /// </summary>
        /// <param name="code">The code of the answer, or null for the folder.</param>
        /// <returns>503 with <c>Retry-After</c>.</returns>
        protected static IActionResult Unavailable(string? code = null)
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, code ?? DiGi.Node.Constants.NodeErrorCode.ArtifactsUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        // The room for artifacts is measured at every call that stores something (18 §4.6).
        private async Task<(string? Directory, long QuotaBytes, List<NodeSettingResult>? NodeSettingResults, IActionResult? Refusal)> StorageAsync(int userId, bool isJob, CancellationToken cancellationToken)
        {
            if (Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory) is not string directory)
            {
                return (null, 0, null, Unavailable());
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(userId, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return (null, 0, null, Unavailable(DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable));
            }

            NodeStorageState nodeStorageState = await nodePostgreSQLConverter.MeasureNodeStorageAsync(nodeServiceState, nodeArtifactDisk, nodeSettingResults, cancellationToken);
            if (nodeStorageState == NodeStorageState.Undefined)
            {
                return (null, 0, null, Unavailable());
            }

            if (nodeStorageState != NodeStorageState.Available && !(isJob && nodeStorageState == NodeStorageState.Limited))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: an upload was refused, the storage is {State}.", GetType().Name, nodeStorageState.ToString());
                return (null, 0, null, Unavailable(DiGi.Node.Constants.NodeErrorCode.StorageFull));
            }

            return (directory, Setting(nodeSettingResults, "artifacts.quotaGB", 20) * DiGi.Node.Constants.Limit.GigabyteBytes, nodeSettingResults, null);
        }

        private static long Setting(List<NodeSettingResult>? nodeSettingResults, string key, long fallback)
        {
            return nodeSettingResults?.Find(x => x.Key == key)?.Value ?? fallback;
        }

        // A step always says how much its outputs take; without a manifest nothing is taken.
        private static long? OutputBytes(NodeArtifactJob? nodeArtifactJob)
        {
            return nodeArtifactJob is null ? null : (nodeArtifactJob.PackageManifest?.Limits?.OutputMiB ?? 0) * 1024L * 1024L;
        }

        private static string PartPath(string directory_Upload, int number)
        {
            return Path.Combine(directory_Upload, number.ToString(CultureInfo.InvariantCulture) + ".gz");
        }

        private static void TryDelete(string path)
        {
            try
            {
                System.IO.File.Delete(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // The sweep deletes it with the folder of the upload.
            }
        }

        private static IActionResult? Refusal(NodeArtifactOutcome nodeArtifactOutcome)
        {
            return nodeArtifactOutcome switch
            {
                NodeArtifactOutcome.Done => null,
                NodeArtifactOutcome.NotFound => Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such upload."),
                NodeArtifactOutcome.Conflict => Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The upload is committed already."),
                NodeArtifactOutcome.TooLarge => Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The parts together are larger than an artifact may be."),
                NodeArtifactOutcome.LimitReached => Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "The account has too many unfinished uploads.", Constants.Default.RetryAfterSeconds),
                NodeArtifactOutcome.QuotaExceeded => Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.QuotaExceeded, "The stored files of the account would exceed their limit."),
                NodeArtifactOutcome.OutputLimitExceeded => Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.OutputLimitExceeded, "The outputs of the job are larger than its package says."),
                _ => Unavailable(DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable),
            };
        }
    }
}
