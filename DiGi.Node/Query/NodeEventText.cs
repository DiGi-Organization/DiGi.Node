using DiGi.Node.Enums;
using System;
using System.Globalization;
using System.Text.Json.Nodes;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Renders the sentence of an event in English from its type and its data (17 §7.1). One place for the feed, the tray, e-mail and the Assistant.
        /// <para>Only the fields a sentence names are read, each through <see cref="NodeEventDataText"/>, so a value the data carries that nobody planned for - a secret, a job input - never reaches the text. A value that is missing leaves the sentence shorter, never broken, and an event of a type without text still reads as a sentence. The names in the data are chosen by others and are text, not markup.</para>
        /// </summary>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="dataJson">The data of the event as JSON, or null; text that is not a JSON object reads as no data.</param>
        /// <param name="nodeEventActor">Who caused the event; it adds "by you" and the like to the sentences that tell who started a job.</param>
        /// <returns>The sentence, never empty.</returns>
        public static string NodeEventText(NodeEventType nodeEventType, string? dataJson, NodeEventActor nodeEventActor = NodeEventActor.Undefined)
        {
            JsonObject? jsonObject = null;
            if (!string.IsNullOrWhiteSpace(dataJson))
            {
                try
                {
                    jsonObject = JsonNode.Parse(dataJson!) as JsonObject;
                }
                catch (System.Text.Json.JsonException)
                {
                    jsonObject = null;
                }
            }

            string? machineName = jsonObject.NodeEventDataText("machineName");
            string? packageName = jsonObject.NodeEventDataText("packageName");
            string? packageVersion = jsonObject.NodeEventDataText("packageVersion");
            string? version = jsonObject.NodeEventDataText("version");
            string? summary = jsonObject.NodeEventDataText("summary");
            string? country = jsonObject.NodeEventDataText("country");
            string? days = jsonObject.NodeEventDataText("days");

            // The sentences begin with "Machine 'X'" or "A machine" and carry the same words inside.
            string machine_Start = machineName is null ? "A machine" : $"Machine '{machineName}'";
            string machine_Inline = machineName is null ? "a machine" : $"machine '{machineName}'";
            string machine_Short = machineName is null ? "its machine" : $"'{machineName}'";
            string onMachine = machineName is null ? string.Empty : $" on '{machineName}'";

            string job = packageName is null ? "A job" : $"Job '{packageName}{(packageVersion is null ? string.Empty : " " + packageVersion)}'";
            string job_Inline = packageName is null ? "a job" : $"job '{packageName}{(packageVersion is null ? string.Empty : " " + packageVersion)}'";

            string? workflowName = jsonObject.NodeEventDataText("workflowName");
            string? workflowVersion = jsonObject.NodeEventDataText("workflowVersion");
            string workflow = workflowName is null ? "A workflow" : $"Workflow '{workflowName}{(workflowVersion is null ? string.Empty : " " + workflowVersion)}'";

            string by = nodeEventActor switch
            {
                NodeEventActor.User => " by you",
                NodeEventActor.Assistant => " by the AI Assistant",
                NodeEventActor.AccessToken => jsonObject.NodeEventDataText("tokenName") is string tokenName ? $" by the access token '{tokenName}'" : " by an access token",
                _ => string.Empty,
            };

            // Why it ended, in plain words; the data holds the NodeJobReason as a number or as its name.
            NodeJobReason nodeJobReason = Reason(jsonObject, "reason");
            string? reason = ReasonText(nodeJobReason);
            string because = reason is null ? string.Empty : $": {reason}";
            // What allowed a run of an AI model without asking, and who wants something from the user.
            string allowedBy = jsonObject.NodeEventDataText("allowedBy") is string allowedBy_Temp ? $" Allowed by: {allowedBy_Temp}." : string.Empty;
            string? tokenName_Model = jsonObject.NodeEventDataText("tokenName");
            string model = tokenName_Model is null ? "The AI Assistant" : $"The access token '{tokenName_Model}'";
            string subject = tokenName_Model is null ? "the AI Assistant" : $"the access token '{tokenName_Model}'";
            string run = workflowName is null ? $"{job_Inline}{onMachine}" : $"{workflow.Substring(0, 1).ToLowerInvariant()}{workflow.Substring(1)}";

            // A date of the data, written as year-month-day.
            string? date = null;
            if (jsonObject.NodeEventDataText("effectiveAt") is string effectiveAt && DateTimeOffset.TryParse(effectiveAt, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset dateTimeOffset))
            {
                date = dateTimeOffset.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            long failedCount = Count("failedCount");
            long totalCount = Count("totalCount");

            string toVersion = version is null ? string.Empty : $" to version {version}";

            switch (nodeEventType)
            {
                case NodeEventType.NodePaired:
                    return $"{machine_Start} was paired to your account{(country is null ? string.Empty : $" (country {country})")}.";

                case NodeEventType.NodeRemoved:
                    return $"{machine_Start} was removed.";

                case NodeEventType.NodeReplaced:
                    return $"A new machine took the place of {machine_Inline}, with its name, history and access.";

                case NodeEventType.PairingFromNewCountry:
                    return $"A pairing was approved for your account from a country not seen before{(country is null ? string.Empty : $" ({country})")}.";

                case NodeEventType.NodeRenamed:
                    return jsonObject.NodeEventDataText("newName") is string newName ? $"{machine_Start} was renamed to '{newName}'." : $"{machine_Start} was renamed.";

                case NodeEventType.NodeOfflineWithJob:
                    return $"{machine_Start} went offline while it held a job.";

                case NodeEventType.NodeOffline:
                    return $"{machine_Start} has been offline for more than 24 hours.";

                case NodeEventType.NodeReturned:
                    return $"{machine_Start} is back online after more than 24 hours.";

                case NodeEventType.NodeUnusedSoon:
                    return $"{machine_Start} has been unused for 83 days and will be disconnected in {days ?? "7"} days. Start its tray application to keep it.";

                case NodeEventType.NodeUnused:
                    return $"{machine_Start} was disconnected after 90 days unused.";

                case NodeEventType.NodeKeyDowngraded:
                    return $"The key of {machine_Inline} moved from the TPM to software storage at a rotation.";

                case NodeEventType.NodeSessionFailures:
                    return $"Sessions of {machine_Inline} failed repeatedly on a wrong signature.";

                case NodeEventType.NodeKeyRenewed:
                    return $"The key of {machine_Inline} was renewed.";

                case NodeEventType.NodeUpdateAvailable:
                    return $"An update{toVersion} is available for {machine_Inline}.";

                case NodeEventType.NodeUpdateRequired:
                    return $"{machine_Start} must be updated{toVersion} before it takes jobs.";

                case NodeEventType.NodeUpdated:
                    return $"{machine_Start} was updated{toVersion}.";

                case NodeEventType.NodeSandboxFailed:
                    return $"The sandbox check failed on {machine_Inline}; it takes no jobs.";

                case NodeEventType.NodeSpecificationChanged:
                    return jsonObject.NodeEventDataText("change") is string change ? $"The specification of {machine_Inline} changed: {change}." : $"The specification of {machine_Inline} changed.";

                case NodeEventType.NodeKeyListStale:
                    return $"{machine_Start} could not refresh the list of trusted keys; user scripts will stop on it{(days is null ? string.Empty : $" in {days} days")}.";

                case NodeEventType.JobCreated:
                    return $"{job} was created{by}{onMachine}.{allowedBy}";

                case NodeEventType.JobStarted:
                    return $"{job} started{onMachine}.";

                case NodeEventType.JobInterrupted:
                    return $"{job} was interrupted and waits for {machine_Short} to come back{because}.";

                case NodeEventType.JobResumed:
                    return $"{job} resumed{onMachine}.";

                case NodeEventType.JobMoved:
                    return $"{job} moved to another machine{onMachine} and continues from its checkpoint.";

                case NodeEventType.JobHandedBack:
                    return $"{job} was handed back to the queue{because}.";

                case NodeEventType.JobSucceeded:
                    return summary is null ? $"{job} finished{onMachine}." : $"{job} finished{onMachine}: {summary}.";

                case NodeEventType.JobFailed:
                    return $"{job} failed{onMachine}{because}. The log tells more.";

                case NodeEventType.JobCanceled:
                    return nodeJobReason switch
                    {
                        NodeJobReason.User => $"{job} was cancelled by you.",
                        NodeJobReason.NodeOwner => $"{job} was cancelled by the machine's owner.",
                        NodeJobReason.AtMachine => $"{job} was cancelled at the machine.",
                        _ => reason is null ? $"{job} was cancelled{by}." : $"{job} was cancelled: {reason}.",
                    };

                case NodeEventType.JobExpired:
                    return $"{job} expired: it was not finished in time{because}.";

                case NodeEventType.JobFinishedLate:
                    return $"{job} finished late; its result arrived in time and was kept.";

                case NodeEventType.JobResultUnused:
                    return $"The result of {job_Inline} arrived after the job had ended another way and was not used.";

                case NodeEventType.JobDeletionUpcoming:
                    return $"The results and the log of {job_Inline} will be deleted in {days ?? "7"} days. Download what you need.";

                case NodeEventType.JobCannotStart:
                    return $"{job} cannot start: no machine that fits is available.";

                case NodeEventType.JobWaitingLong:
                    return $"{job} has waited for a machine for 6 days and will end tomorrow.";

                case NodeEventType.SettingChanged:
                    return jsonObject.NodeEventDataText("key") is string key_Changed
                        ? $"The limit '{key_Changed}' of your account was changed{FromTo(jsonObject)}."
                        : "A limit of your account was changed.";

                case NodeEventType.RetentionShortened:
                    return jsonObject.NodeEventDataText("key") is string key_Retention
                        ? $"Data will be kept for a shorter time{(date is null ? string.Empty : $" from {date}")}: '{key_Retention}' changes{FromTo(jsonObject)}."
                        : $"Data will be kept for a shorter time{(date is null ? string.Empty : $" from {date}")}.";

                case NodeEventType.PairingLocked:
                    return jsonObject.NodeEventDataText("failedApprovals") is string failedApprovals
                        ? $"Pairing approvals for your account were locked after {failedApprovals} failed attempts."
                        : "Pairing approvals for your account were locked after repeated failed attempts.";

                case NodeEventType.AccountDisconnected:
                    return jsonObject.NodeEventDataText("count") is string count
                        ? $"The operator disconnected every machine of your account ({count})."
                        : "The operator disconnected every machine of your account.";

                case NodeEventType.OperatorAlarm:
                    return jsonObject.NodeEventDataText("alarm") is string alarm ? $"Operator alarm: {alarm}." : "Operator alarm.";

                case NodeEventType.NodeDisputeCleared:
                    return nodeEventActor == NodeEventActor.User
                        ? $"An owner cleared the dispute mark of {machine_Inline}."
                        : $"The operator cleared the dispute mark of {machine_Inline}.";

                case NodeEventType.WorkflowStarted:
                    return $"{workflow} was started{by}.{allowedBy}";

                case NodeEventType.WorkflowSucceeded:
                    return failedCount > 0 && totalCount >= failedCount ? $"{workflow} finished: {totalCount - failedCount} of {totalCount} elements succeeded, {failedCount} failed." : $"{workflow} finished.";

                case NodeEventType.WorkflowFailed:
                    string step = jsonObject.NodeEventDataText("stepId") is string stepId ? $" at step '{stepId}'" : string.Empty;
                    string? cause = ReasonText(Reason(jsonObject, "cause"));
                    string? detail = nodeJobReason switch
                    {
                        NodeJobReason.StepFailed when totalCount > 1 && failedCount > 0 => $"{failedCount} of {totalCount} elements failed{(cause is null ? string.Empty : $", most often because {cause}")}",
                        NodeJobReason.StepFailed when totalCount == 1 => cause ?? "its script failed",
                        NodeJobReason.FanOutLimitExceeded when jsonObject.NodeEventDataText("jobCount") is string jobCount && jsonObject.NodeEventDataText("limit") is string limit => $"it would have made {jobCount} jobs, and {limit} are allowed",
                        _ => reason,
                    };

                    // What to try, for the reasons the owner can do something about.
                    string advice = nodeJobReason switch
                    {
                        NodeJobReason.StepFailed => " Open the workflow to see what failed.",
                        NodeJobReason.FanOutLimitExceeded => " Start it with fewer elements.",
                        NodeJobReason.DeadlineExceeded => " Start it with fewer elements, or on more machines.",
                        NodeJobReason.EmptyCollection or NodeJobReason.ParametersRefused => " Check what it was started with.",
                        NodeJobReason.QuotaExceeded => " The stored files of your account need more space than they may take.",
                        NodeJobReason.ArtifactMissing => " Upload the file again and start it again.",
                        _ => string.Empty,
                    };
                    string kept = jsonObject.NodeEventDataText("hasOutputs") == "true" ? " The finished results were kept." : string.Empty;
                    return $"{workflow} failed{step}{(detail is null ? string.Empty : $": {detail}")}.{kept}{advice}";

                case NodeEventType.WorkflowCanceled:
                    return $"{workflow} was cancelled{because}.";

                case NodeEventType.WorkflowStuck:
                    return $"{workflow} is stuck: for 10 minutes no machine that fits could go on with its jobs.";

                case NodeEventType.NodeResultsDisputed:
                    // The owner of another account's machine is told about the machine alone.
                    string nothing = workflowName is null ? string.Empty : $" Nothing of workflow '{workflowName}{(workflowVersion is null ? string.Empty : " " + workflowVersion)}' was stored.";
                    return $"{machine_Start} is marked as disputed: the server solved a sample of its results again and got other values.{nothing}";

                case NodeEventType.ResultsKeptPrivate:
                    string why = jsonObject.NodeEventDataText("why") == "SolverVersion" ? "they were made with another solver version" : "your account may not write shared data";
                    return $"{workflow} kept its results as your own output and wrote nothing to the shared table: {why}.";

                case NodeEventType.ApprovalRequested:
                    return $"{model} wants to run {run}.";

                case NodeEventType.CancelRequested:
                    return $"{model} asked to cancel {run}. Cancel it yourself if it should stop.";

                case NodeEventType.PermissionsLoosened:
                    return $"The AI permissions of {subject} were loosened.";

                case NodeEventType.AccessTokenCreated:
                    string named = tokenName_Model is null ? "An access token" : $"The access token '{tokenName_Model}'";
                    string scoped = jsonObject.NodeEventDataText("scope") is string scope ? $" with the scope {scope}" : string.Empty;
                    return $"{named}{scoped} was created{(date is null ? string.Empty : $" on {date}")}.";

                default:
                    return "Something happened.";
            }

            long Count(string key)
            {
                return long.TryParse(jsonObject.NodeEventDataText(key), NumberStyles.None, CultureInfo.InvariantCulture, out long count_Value) ? count_Value : 0;
            }

            static NodeJobReason Reason(JsonObject? jsonObject_Values, string key)
            {
                return Enum.TryParse(jsonObject_Values.NodeEventDataText(key), true, out NodeJobReason nodeJobReason_Value) ? nodeJobReason_Value : NodeJobReason.Undefined;
            }

            static string? ReasonText(NodeJobReason nodeJobReason_Text)
            {
                return nodeJobReason_Text switch
                {
                    NodeJobReason.User => "you cancelled it",
                    NodeJobReason.NodeOwner => "the machine's owner cancelled it",
                    NodeJobReason.AtMachine => "it was cancelled at the machine",
                    NodeJobReason.AccessRevoked => "access to the machine was revoked",
                    NodeJobReason.NodeDeleted => "its machine was removed",
                    NodeJobReason.LeaseExpired => "the machine stopped answering",
                    NodeJobReason.Shutdown => "the machine was shut down",
                    NodeJobReason.Sleep => "the machine went to sleep",
                    NodeJobReason.NodeExit => "the tray application was closed",
                    NodeJobReason.Update => "the machine was being updated",
                    NodeJobReason.CompletedElsewhere => "it was finished on another machine",
                    NodeJobReason.Timeout => "it ran out of time",
                    NodeJobReason.Crash => "the script stopped unexpectedly",
                    NodeJobReason.PackageRejected => "the machine did not accept the script",
                    NodeJobReason.LowMemory => "the machine ran low on memory",
                    NodeJobReason.UserActive => "somebody was using the machine",
                    NodeJobReason.HandedBack => "it was handed back to the queue",
                    NodeJobReason.ApprovalDenied => "the approval was denied",
                    NodeJobReason.ApprovalExpired => "the approval was not given in time",
                    NodeJobReason.AiPaused => "AI models are paused for your account",
                    NodeJobReason.AccountDeleted => "the account was deleted",
                    NodeJobReason.PackageDisabled => "its script was withdrawn",
                    NodeJobReason.GpuUnavailable => "the graphics processor was not available",
                    NodeJobReason.OutputMismatch => "the output did not match the declared one",
                    NodeJobReason.OutputLimitExceeded => "the output was over its limit",
                    NodeJobReason.QuotaExceeded => "a quota was exceeded",
                    NodeJobReason.StoppedByOperator => "the operator stopped it",
                    NodeJobReason.OnBattery => "the machine runs on battery",
                    NodeJobReason.NeverStarted => "it never started",
                    NodeJobReason.MemoryLimit => "it needed more memory than its limit",
                    NodeJobReason.FanOutLimitExceeded => "a step would have made more jobs than allowed",
                    NodeJobReason.DeadlineExceeded => "it did not end before its deadline",
                    NodeJobReason.StepFailed => "too many elements of a step failed",
                    NodeJobReason.EmptyCollection => "a step had nothing to run over",
                    NodeJobReason.ArtifactMissing => "a file it needs is gone from the server",
                    NodeJobReason.ParametersRefused => "a step cannot run with the values it was given",
                    NodeJobReason.ResultMismatch => "the server's check got other results",
                    _ => null,
                };
            }

            static string FromTo(JsonObject? jsonObject_Values)
            {
                string? oldValue = jsonObject_Values.NodeEventDataText("oldValue");
                string? newValue = jsonObject_Values.NodeEventDataText("newValue");
                if (oldValue is not null && newValue is not null)
                {
                    return $" from {oldValue} to {newValue}";
                }

                return newValue is null ? string.Empty : $" to {newValue}";
            }
        }
    }
}
