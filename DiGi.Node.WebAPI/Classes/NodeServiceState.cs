using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The settings of the running service. <c>Node.json</c> is read again when the file or the <c>release.json</c> it points to changes, so the kill switch works without a restart.
    /// <para>Switching the service on again starts the startup grace once more (16 §7.1): the machines that were silent while it was off are not taken as gone.</para>
    /// <para>It is also where the service raises its operator alarms (17 §3.6, D92): <see cref="RaiseAlarm"/> and <see cref="CloseAlarm"/> write them in the background, one after the other, so a request never waits for them and never fails because of them.</para>
    /// </summary>
    public class NodeServiceState
    {
        private readonly string? directory;
        private readonly Lock @lock = new();
        private readonly TimeProvider timeProvider;
        private readonly NodePostgreSQLConverter? nodePostgreSQLConverter;
        private readonly IUserDirectory? userDirectory;

        private readonly Dictionary<string, object> alarmRaises_Pending = new(StringComparer.Ordinal);
        private Task alarmTail = Task.CompletedTask;
        private NodeConfiguration? nodeConfiguration;
        private DateTimeOffset startedAt;
        private DateTime writeTime;
        private DateTime writeTime_Release;

        private string? minimumVersion_Valid;
        private string? nextMinimumVersion_Valid;
        private DateTimeOffset? nextMinimumVersionAt_Valid;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServiceState"/> class. The service starts now.
        /// </summary>
        /// <param name="directory">The folder of <c>Node.json</c>.</param>
        /// <param name="nodeStartupGrace">The grace the service started with, or null for a new one.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="nodePostgreSQLConverter">The database the operator alarms are written to; null writes none, and the log tells them.</param>
        /// <param name="userDirectory">The accounts of the platform, to copy the address of an operator into its event; null on a host without the user extension.</param>
        public NodeServiceState(string? directory, NodeStartupGrace? nodeStartupGrace = null, TimeProvider? timeProvider = null, NodePostgreSQLConverter? nodePostgreSQLConverter = null, IUserDirectory? userDirectory = null)
        {
            this.directory = directory;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.userDirectory = userDirectory;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            NodeStartupGrace = nodeStartupGrace ?? new NodeStartupGrace();
            startedAt = this.timeProvider.GetUtcNow();
        }

        /// <summary>
        /// Gets the folder of the extension the settings are read from.
        /// </summary>
        public string? Directory => directory;

        /// <summary>
        /// Gets the grace after a start, or after the service was switched on again.
        /// </summary>
        public NodeStartupGrace NodeStartupGrace { get; }

        /// <summary>
        /// Gets or sets how much room the disk of the artifacts had when it was last measured, by an upload, a start of a workflow or the timer. Undefined before the first time.
        /// </summary>
        public NodeStorageState StorageState { get; set; }

        /// <summary>
        /// Gets the settings as the file holds them now. A missing or unreadable file answers settings that switch the service off.
        /// </summary>
        public NodeConfiguration NodeConfiguration
        {
            get
            {
                lock (@lock)
                {
                    DateTime writeTime_Current = string.IsNullOrWhiteSpace(directory) ? default : File.GetLastWriteTimeUtc(Path.Combine(directory, Constants.FileName.NodeConfiguration));
                    // release.json counts as well: a minimum that was ignored because no release reached it applies
                    // once the release is published, without a touch of Node.json.
                    if (nodeConfiguration is not null && writeTime_Current == writeTime && WriteTimeRelease(nodeConfiguration.ReleasesDirectory) == writeTime_Release)
                    {
                        return nodeConfiguration;
                    }

                    NodeConfiguration nodeConfiguration_Temp = Create.NodeConfiguration(directory);

                    // D91 (04 §7, 09 §5.1): a minimumVersion above the newest published release would refuse every
                    // tray alive. It is ignored and the last valid one is kept. Without release information no
                    // minimum is ignored (D10).
                    // Taken before the file is read, so a release published meanwhile is read again by the next request.
                    DateTime writeTime_Release_Current = WriteTimeRelease(nodeConfiguration_Temp.ReleasesDirectory);
                    DiGi.Node.Classes.NodeRelease? nodeRelease = Query.NodeRelease(directory, nodeConfiguration_Temp.ReleasesDirectory);
                    if (nodeConfiguration_Temp.MinimumVersion is string minimumVersion_Temp)
                    {
                        if (nodeRelease is not null && !DiGi.Node.Query.IsVersionSupported(nodeRelease.Version, minimumVersion_Temp))
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: minimumVersion {Minimum} is above the newest release {Latest} and is ignored.", nameof(NodeServiceState), minimumVersion_Temp, nodeRelease.Version ?? string.Empty);

                            // D92: the Warning alarm of the operator. The versions are the operator's own settings and the published release, no data of a user.
                            JsonObject data_Alarm = new()
                            {
                                ["alarm"] = "minimumVersion is above the newest release and was ignored",
                                ["step"] = "release check",
                                ["minimumVersion"] = minimumVersion_Temp.Length > 50 ? minimumVersion_Temp.Substring(0, 50) : minimumVersion_Temp,
                                ["newestRelease"] = nodeRelease.Version is string version_Alarm && version_Alarm.Length > 50 ? version_Alarm.Substring(0, 50) : nodeRelease.Version ?? string.Empty,
                            };

                            Raise(DiGi.Node.Constants.AlarmKey.MinimumVersionIgnored, NodeEventSeverity.Warning, data_Alarm, nodeConfiguration_Temp.OperatorUserIds);
                        }
                        else
                        {
                            minimumVersion_Valid = minimumVersion_Temp;
                            CloseAlarm(DiGi.Node.Constants.AlarmKey.MinimumVersionIgnored);
                        }
                    }
                    else
                    {
                        minimumVersion_Valid = null;
                        CloseAlarm(DiGi.Node.Constants.AlarmKey.MinimumVersionIgnored);
                    }

                    if (nodeConfiguration_Temp.NextMinimumVersion is string nextMinimumVersion_Temp)
                    {
                        if (nodeRelease is not null && !DiGi.Node.Query.IsVersionSupported(nodeRelease.Version, nextMinimumVersion_Temp))
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: nextMinimumVersion {Minimum} is above the newest release {Latest} and is ignored.", nameof(NodeServiceState), nextMinimumVersion_Temp, nodeRelease.Version ?? string.Empty);
                            nextMinimumVersion_Valid = null;
                            nextMinimumVersionAt_Valid = null;
                        }
                        else
                        {
                            nextMinimumVersion_Valid = nextMinimumVersion_Temp;
                            nextMinimumVersionAt_Valid = nodeConfiguration_Temp.NextMinimumVersionAt;
                        }
                    }
                    else
                    {
                        nextMinimumVersion_Valid = null;
                        nextMinimumVersionAt_Valid = null;
                    }

                    nodeConfiguration_Temp = new NodeConfiguration(
                        nodeConfiguration_Temp.Enabled,
                        nodeConfiguration_Temp.OperatorUserIds,
                        nodeConfiguration_Temp.ProblemReportAddress,
                        nodeConfiguration_Temp.MinimumWindowsBuild,
                        minimumVersion_Valid,
                        nextMinimumVersion_Valid,
                        nextMinimumVersionAt_Valid,
                        nodeConfiguration_Temp.ReleasesDirectory,
                        nodeConfiguration_Temp.SolverVersion,
                        nodeConfiguration_Temp.ArtifactsDirectory,
                        nodeConfiguration_Temp.WorkflowsDirectory);

                    if (nodeConfiguration is not null && !nodeConfiguration.Enabled && nodeConfiguration_Temp.Enabled)
                    {
                        NodeStartupGrace.Restart();
                        startedAt = timeProvider.GetUtcNow();
                        Serilog.Modify.Log("{Type}: the node features are switched on again.", nameof(NodeServiceState));
                    }

                    nodeConfiguration = nodeConfiguration_Temp;
                    writeTime = writeTime_Current;
                    writeTime_Release = writeTime_Release_Current;

                    return nodeConfiguration;
                }
            }
        }

        /// <summary>
        /// Gets the time the service started, or was last switched on again, as far as a request has seen it.
        /// </summary>
        public DateTimeOffset StartedAt
        {
            get
            {
                lock (@lock)
                {
                    return startedAt;
                }
            }
        }

        /// <summary>
        /// Raises an operator alarm in the background (17 §3.6, D92): the caller does not wait for the database, and an alarm that cannot be written is logged, never thrown. It is raised once and again only after it was over (<see cref="CloseAlarm"/>). While a raise of the same key is still waiting to be written, a further one adds nothing, so a condition that repeats with every request cannot queue work without end.
        /// </summary>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        /// <param name="nodeEventSeverity">How important the alarm is.</param>
        /// <param name="data">The data of the alarm: <c>alarm</c> (its text) and the name of the machine or step, never a job's input, result or log, and no secret.</param>
        public void RaiseAlarm(string key, NodeEventSeverity nodeEventSeverity, JsonObject data)
        {
            Raise(key, nodeEventSeverity, data, NodeConfiguration.OperatorUserIds);
        }

        /// <summary>
        /// Ends the open operator alarm of a key in the background, so that the condition may raise it again. The caller does not wait for the database and nothing is thrown.
        /// </summary>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        public void CloseAlarm(string key)
        {
            if (nodePostgreSQLConverter is null)
            {
                return;
            }

            lock (@lock)
            {
                // A raise that follows this close has to be written after it.
                alarmRaises_Pending.Remove(key);
                Enqueue(() => nodePostgreSQLConverter.CloseNodeOperatorAlarmAsync(key));
            }
        }

        private void Raise(string key, NodeEventSeverity nodeEventSeverity, JsonObject data, IEnumerable<int>? operatorUserIds)
        {
            if (nodePostgreSQLConverter is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: operator alarm {Key} ({Severity}) has no database to be written to.", nameof(NodeServiceState), key, nodeEventSeverity.ToString());
                return;
            }

            // The accounts are read now: the file may change before the alarm is written.
            int[]? operatorUserIds_Temp = operatorUserIds is null ? null : [.. operatorUserIds];
            lock (@lock)
            {
                // The mark of this raise: a close may let a newer one of the same key wait, whose mark this one must not take away.
                object mark = new();
                if (!alarmRaises_Pending.TryAdd(key, mark))
                {
                    return;
                }

                Enqueue(async () =>
                {
                    try
                    {
                        await nodePostgreSQLConverter.RaiseNodeOperatorAlarmAsync(userDirectory, operatorUserIds_Temp, key, nodeEventSeverity, data);
                    }
                    finally
                    {
                        lock (@lock)
                        {
                            if (alarmRaises_Pending.TryGetValue(key, out object? mark_Pending) && ReferenceEquals(mark_Pending, mark))
                            {
                                alarmRaises_Pending.Remove(key);
                            }
                        }
                    }
                });
            }
        }

        // One after the other, so an alarm that is raised and then ended cannot be written in the other order. The work never throws.
        private void Enqueue(Func<Task> func)
        {
            lock (@lock)
            {
                alarmTail = alarmTail.ContinueWith(_ => func(), TaskScheduler.Default).Unwrap();
            }
        }

        private DateTime WriteTimeRelease(string? releasesDirectory)
        {
            return Query.ReleasesDirectory(directory, releasesDirectory) is string directory_Releases ? File.GetLastWriteTimeUtc(Path.Combine(directory_Releases, Constants.FileName.NodeRelease)) : default;
        }
    }
}
