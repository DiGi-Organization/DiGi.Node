using DiGi.Node.PostgreSQL.Classes;
using System;
using System.IO;
using System.Threading;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The settings of the running service. <c>Node.json</c> is read again when the file changes, so the kill switch works without a restart.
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
                    if (nodeConfiguration is not null && writeTime_Current == writeTime)
                    {
                        return nodeConfiguration;
                    }

                    NodeConfiguration nodeConfiguration_Temp = Create.NodeConfiguration(directory);
                    if (nodeConfiguration is not null && !nodeConfiguration.Enabled && nodeConfiguration_Temp.Enabled)
                    {
                        NodeStartupGrace.Restart();
                        startedAt = timeProvider.GetUtcNow();
                        Serilog.Modify.Log("{Type}: the node features are switched on again.", nameof(NodeServiceState));
                    }

                    nodeConfiguration = nodeConfiguration_Temp;
                    writeTime = writeTime_Current;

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
    }
}
