using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The server values the status of a machine depends on. The defaults are the agreed ones.
    /// </summary>
    public class NodeStatusOptions : SerializableOptions, INodeSerializableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStatusOptions"/> class with the default values.
        /// </summary>
        public NodeStatusOptions()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStatusOptions"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeStatusOptions">The instance to copy, or null for the default values.</param>
        public NodeStatusOptions(NodeStatusOptions? nodeStatusOptions)
            : base(nodeStatusOptions)
        {
            if (nodeStatusOptions is not null)
            {
                LeaseSeconds = nodeStatusOptions.LeaseSeconds;
                MaxWaitSeconds = nodeStatusOptions.MaxWaitSeconds;
                MinimumVersion = nodeStatusOptions.MinimumVersion;
                MinimumWindowsBuild = nodeStatusOptions.MinimumWindowsBuild;
                NextHeartbeatSeconds = nodeStatusOptions.NextHeartbeatSeconds;
                ServerStartedAt = nodeStatusOptions.ServerStartedAt;
                StartGraceSeconds = nodeStatusOptions.StartGraceSeconds;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStatusOptions"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeStatusOptions(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets or sets the number of seconds a lease lasts without a renewal.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(LeaseSeconds))]
        public int LeaseSeconds { get; set; } = 120;

        /// <summary>
        /// Gets or sets the number of seconds a heartbeat is held open; 0 switches the long-poll off.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxWaitSeconds))]
        public int MaxWaitSeconds { get; set; } = 10;

        /// <summary>
        /// Gets or sets the oldest application version that gets jobs, or null when there is none.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MinimumVersion))]
        public string? MinimumVersion { get; set; }

        /// <summary>
        /// Gets or sets the oldest Windows build that gets jobs, or null when there is none. An unknown build of a machine is refused either way.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MinimumWindowsBuild))]
        public int? MinimumWindowsBuild { get; set; }

        /// <summary>
        /// Gets or sets the number of seconds between two heartbeats without the long-poll.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(NextHeartbeatSeconds))]
        public int NextHeartbeatSeconds { get; set; } = 15;

        /// <summary>
        /// Gets or sets the time the server started, or the kill switch was turned on again; null when there is no start to wait for.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(ServerStartedAt))]
        public DateTimeOffset? ServerStartedAt { get; set; }

        /// <summary>
        /// Gets or sets the number of seconds after a server start in which a silent machine is not called unavailable and no lease runs out.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(StartGraceSeconds))]
        public int StartGraceSeconds { get; set; } = 180;
    }
}
