using DiGi.Node.PostgreSQL.Classes;
using System;
using System.IO;
using System.Threading;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The settings of the running service. <c>Node.json</c> is read again when the file or the <c>release.json</c> it points to changes, so the kill switch works without a restart.
    /// <para>Switching the service on again starts the startup grace once more (16 §7.1): the machines that were silent while it was off are not taken as gone.</para>
    /// </summary>
    public class NodeServiceState
    {
        private readonly string? directory;
        private readonly Lock @lock = new();
        private readonly TimeProvider timeProvider;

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
        public NodeServiceState(string? directory, NodeStartupGrace? nodeStartupGrace = null, TimeProvider? timeProvider = null)
        {
            this.directory = directory;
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
                            // TODO [OperatorAlarm] The D92 Warning alarm of phase 1 is written when the alarm
                            // storage of stage 8 exists; until then the refusal is in the log.
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: minimumVersion {Minimum} is above the newest release {Latest} and is ignored.", nameof(NodeServiceState), minimumVersion_Temp, nodeRelease.Version ?? string.Empty);
                        }
                        else
                        {
                            minimumVersion_Valid = minimumVersion_Temp;
                        }
                    }
                    else
                    {
                        minimumVersion_Valid = null;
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
                        nodeConfiguration_Temp.ReleasesDirectory);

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

        private DateTime WriteTimeRelease(string? releasesDirectory)
        {
            if (string.IsNullOrWhiteSpace(releasesDirectory))
            {
                return default;
            }

            // The path Query.NodeRelease reads.
            string directory_Base = string.IsNullOrWhiteSpace(directory) ? System.IO.Directory.GetCurrentDirectory() : Path.GetFullPath(directory);
            return File.GetLastWriteTimeUtc(Path.Combine(Path.GetFullPath(releasesDirectory, directory_Base), Constants.FileName.NodeRelease));
        }
    }
}
