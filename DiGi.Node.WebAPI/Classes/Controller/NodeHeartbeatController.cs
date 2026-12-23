using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The heartbeat of a machine (<c>node/heartbeat</c>, 04 §3): the control channel a tray keeps open, which stores what it reports and answers what the machine must know - the jobs to stop, whether one is claimable, the serials that fetch changed data, and the version rules.
    /// <para>A machine with room for another job long-polls (<c>?wait=</c>, D39): the answer is held up to <c>maxWaitSeconds</c> and comes at once when there is a job to claim or to stop, or something wakes the machine. A standing condition - the kill switch, a stored stop, an old version - is held like any other answer, so it never makes a machine ask in a loop. The server's hold is capped at 55 s (the proxies cut at 60 s, D33). With <c>maxWaitSeconds = 0</c> every machine falls back to plain polling.</para>
    /// <para>The kill switch does not 503 here: the heartbeat answers with its <c>Code</c> and the cancels, and nothing is claimed (D36). A machine below the minimum version is answered as usual - it keeps heartbeating, so the web still sees it (04 §7).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/heartbeat")]
    public class NodeHeartbeatController : DiGi.WebAPI.Classes.WebAPIController
    {
        private static readonly TimeSpan ServerHoldCeiling = TimeSpan.FromSeconds(55);

        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes a held heartbeat.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeHeartbeatController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeHeartbeatSignal nodeHeartbeatSignal, TimeProvider timeProvider)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Reports the state of a machine and takes the answer back (04 §3).
        /// </summary>
        /// <param name="wait">The longest time the machine lets this request be held, in seconds; 0 polls.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeHeartbeatRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeHeartbeatResult"/>; 400 for an invalid body; 401 for no session or a machine that is gone; 503 when the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeHeartbeatController)}_{nameof(HeartbeatAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> HeartbeatAsync([FromQuery] int wait, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            try
            {
                return await AnswerAsync(wait, jsonObject, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or TimeoutException)
            {
                // A database that does not answer is not a lost session: the tray asks again (04 §1).
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the database did not answer ({Error}).", nameof(NodeHeartbeatController), exception.GetType().Name);
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }
        }

        private static int Value(List<NodeSettingResult> nodeSettingResults, string key, int fallback)
        {
            return nodeSettingResults.Find(x => x.Key == key) is NodeSettingResult nodeSettingResult ? (int)Math.Clamp(nodeSettingResult.Value, int.MinValue, int.MaxValue) : fallback;
        }

        private async Task<IActionResult> AnswerAsync(int wait, JsonObject? jsonObject, CancellationToken cancellationToken)
        {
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

            NodeHeartbeatRequest nodeHeartbeatRequest = new(jsonObject);

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            int maxWaitSeconds = Value(nodeSettingResults, "heartbeat.maxWaitSeconds", 10);
            int nextHeartbeatSeconds = Value(nodeSettingResults, "heartbeat.nextSeconds", 15);
            int resumeWindowSeconds = checked(Value(nodeSettingResults, "jobs.resumeWindowMinutes", 10) * 60);
            int resumeLimitSeconds = checked(Value(nodeSettingResults, "jobs.resumeLimitHours", 24) * 3600);

            // The same rule as for the machine name at pairing (04 §2.1 rule 2); an invalid name clears the stored one
            // rather than failing the heartbeat.
            string? displayName = nodeHeartbeatRequest.DisplayName;
            if (string.IsNullOrWhiteSpace(displayName) || displayName.Length > 100 || Query.HasControlCharacters(displayName))
            {
                displayName = null;
            }

            // The one UPDATE per request of 04 §3: what the machine reports is stored as it stands, and a consent
            // given at the machine is never created here - only withdrawn (15 §3.1).
            bool acceptSharedJobs = nodeHeartbeatRequest.Settings?.AcceptSharedJobs ?? true;
            DiGi.Node.Classes.Node node = new(
                nodeSessionIdentity.Node.Id,
                nodeSessionIdentity.Node.UserId,
                nodeSessionIdentity.Node.Email,
                nodeSessionIdentity.Node.KeyKind,
                nodeSessionIdentity.Node.KeyCreatedAt,
                nodeSessionIdentity.Node.MachineName,
                displayName,
                nodeHeartbeatRequest.AppVersion,
                nodeHeartbeatRequest.WorkerVersion,
                nodeHeartbeatRequest.RuntimeApi,
                nodeHeartbeatRequest.Specification,
                null,
                nodeHeartbeatRequest.Budget,
                nodeHeartbeatRequest.Settings?.MaxCpuPercent,
                nodeHeartbeatRequest.OnBattery,
                nodeHeartbeatRequest.Settings?.RunOnBattery,
                nodeHeartbeatRequest.CpuPercent,
                nodeHeartbeatRequest.AvailableMemoryMiB,
                nodeHeartbeatRequest.DownKbps,
                nodeHeartbeatRequest.RttMs,
                nodeHeartbeatRequest.SandboxOk,
                nodeHeartbeatRequest.State,
                nodeHeartbeatRequest.BusyReason,
                acceptSharedJobs,
                nodeHeartbeatRequest.Settings?.OwnerJobsFirst ?? true,
                null,
                null,
                null,
                null);

            if (!await nodePostgreSQLConverter.UpdateNodeHeartbeatAsync(node, cancellationToken: cancellationToken))
            {
                // The machine was revoked or removed while this request travelled: its next request gets 401 (04 §2.3).
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "There is no such machine.");
            }

            Guid nodeId = nodeSessionIdentity.Node.Id;
            string? appVersion = nodeHeartbeatRequest.AppVersion ?? nodeSessionIdentity.Node.AppVersion;
            List<NodeHeldJob>? nodeHeldJobs = nodeHeartbeatRequest.NodeHeldJobs;

            int wait_Seconds = Math.Clamp(wait, 0, 60);
            TimeSpan hold = TimeSpan.FromSeconds(Math.Min(wait_Seconds, maxWaitSeconds));
            if (hold > ServerHoldCeiling)
            {
                hold = ServerHoldCeiling;
            }

            // The waiter is registered before anything is read, so a wake that arrives between the read and the wait
            // is not lost.
            TaskCompletionSource<bool>? taskCompletionSource = hold > TimeSpan.Zero ? nodeHeartbeatSignal.Register(nodeId) : null;
            (NodeConfiguration NodeConfiguration, string? Code, string? MinimumVersion, bool JobAvailable, List<NodeJobCancellation> NodeJobCancellations)? state;
            try
            {
                state = await StateAsync(nodeId, appVersion, nodeHeldJobs, cancellationToken);

                // A long poll is held while there is nothing to do (04 §3.3), also under a standing condition. A wake
                // - a job inserted for this machine, a cancel, a changed serial, a removal - releases it at once.
                if (taskCompletionSource is not null && state is not null && !state.Value.JobAvailable && state.Value.NodeJobCancellations.Count == 0)
                {
                    await NodeHeartbeatSignal.WaitAsync(taskCompletionSource, hold, cancellationToken);

                    // Woken or not, everything is read again: the machine may be gone meanwhile, and Node.json may
                    // have changed. No database connection was held during the wait.
                    nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
                    if (nodeSessionIdentity is null)
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
                    }

                    state = await StateAsync(nodeId, appVersion, nodeHeldJobs, cancellationToken);
                }
            }
            finally
            {
                if (taskCompletionSource is not null)
                {
                    nodeHeartbeatSignal.Unregister(nodeId, taskCompletionSource);
                }
            }

            if (state is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            (NodeConfiguration nodeConfiguration, string? code, string? minimumVersion, bool jobAvailable, List<NodeJobCancellation> nodeJobCancellations) = state.Value;

            long eventSerial = await nodePostgreSQLConverter.NodeEventSerialAsync(nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken) ?? 0;
            long accessSerial = await nodePostgreSQLConverter.NodeAccessSerialAsync(nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken) ?? 0;

            // The tray is asked for its specification again when the one the server holds is not the one it
            // reported (04 §3.1); and for its signed consent when it says yes while the server holds no (15 §3.1).
            // A specification this request carries is stored by now, so it is the one to compare with.
            bool specificationRequested = !string.Equals(nodeHeartbeatRequest.SpecificationHash, DiGi.Node.Query.SpecificationHash(nodeHeartbeatRequest.Specification ?? nodeSessionIdentity.Node.Specification), StringComparison.OrdinalIgnoreCase);
            bool consentRequested = nodeHeartbeatRequest.Settings?.AcceptSharedJobs == true && !nodeSessionIdentity.Node.AcceptSharedJobs;

            NodeHeartbeatResult nodeHeartbeatResult = new(
                jobAvailable,
                nodeJobCancellations,
                minimumVersion,
                Query.NodeRelease(nodeServiceState.Directory, nodeConfiguration.ReleasesDirectory)?.Version,
                nodeConfiguration.MinimumWindowsBuild,
                nodeConfiguration.NextMinimumVersion,
                nodeConfiguration.NextMinimumVersionAt,
                nodeConfiguration.ProblemReportAddress,
                nextHeartbeatSeconds,
                maxWaitSeconds,
                displayName ?? nodeSessionIdentity.Node.MachineName,
                Create.KeyListSignedContent(Query.ReleasesDirectory(nodeServiceState.Directory, nodeConfiguration.ReleasesDirectory)).KeyListSerial(),
                accessSerial,
                eventSerial,
                (int)DiGi.Node.Constants.Duration.Lease.TotalSeconds,
                resumeWindowSeconds,
                resumeLimitSeconds,
                specificationRequested,
                consentRequested,
                code);

            return Content(Core.Convert.ToSystem_String(nodeHeartbeatResult)!, "application/json");
        }

        // What there is to say to the machine now; null when the database does not answer.
        private async Task<(NodeConfiguration NodeConfiguration, string? Code, string? MinimumVersion, bool JobAvailable, List<NodeJobCancellation> NodeJobCancellations)?> StateAsync(Guid nodeId, string? appVersion, List<NodeHeldJob>? nodeHeldJobs, CancellationToken cancellationToken)
        {
            string? code = await nodeServiceState.NodeServiceCodeAsync(nodePostgreSQLConverter, cancellationToken);
            if (code == DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable)
            {
                return null;
            }

            // The version rules of D91: the announced minimum applies by itself on its date. A machine below the
            // minimum gets no new job but keeps heartbeating, so the web still sees it (04 §7).
            NodeConfiguration nodeConfiguration = nodeServiceState.NodeConfiguration;
            string? minimumVersion = Query.MinimumVersion(nodeConfiguration, timeProvider.GetUtcNow());
            if (minimumVersion is not null && !DiGi.Node.Query.IsVersionSupported(appVersion, minimumVersion))
            {
                code = DiGi.Node.Constants.NodeErrorCode.UpdateRequired;
            }

            bool jobAvailable = code is null && await nodePostgreSQLConverter.HasClaimableNodeJobAsync(nodeId, nodeConfiguration.MinimumWindowsBuild, nodeServiceState.StorageState != DiGi.Node.Enums.NodeStorageState.Full, cancellationToken: cancellationToken) == true;

            List<NodeJobCancellation>? nodeJobCancellations = await nodePostgreSQLConverter.NodeJobCancellationsAsync(nodeId, nodeHeldJobs, cancellationToken: cancellationToken);
            if (nodeJobCancellations is null)
            {
                return null;
            }

            return (nodeConfiguration, code, minimumVersion, jobAvailable, nodeJobCancellations);
        }
    }
}
