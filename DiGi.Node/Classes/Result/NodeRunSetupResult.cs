using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One saved setup as it stands now: the version a run would take, what differs from the last time, and the last run (25 §6).
    /// </summary>
    public class NodeRunSetupResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeRunSetup))]
        private readonly NodeRunSetup? nodeRunSetup;

        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid? packageId;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(Differences))]
        private readonly List<NodeRunSetupDifference>? differences;

        [JsonInclude, JsonPropertyName(nameof(LastRunAt))]
        private readonly DateTimeOffset? lastRunAt;

        [JsonInclude, JsonPropertyName(nameof(LastRunFinishedAt))]
        private readonly DateTimeOffset? lastRunFinishedAt;

        [JsonInclude, JsonPropertyName(nameof(LastJobStatus))]
        private readonly NodeJobStatus? lastJobStatus;

        [JsonInclude, JsonPropertyName(nameof(LastWorkflowStatus))]
        private readonly NodeWorkflowStatus? lastWorkflowStatus;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupResult"/> class.
        /// </summary>
        /// <param name="nodeRunSetup">The setup.</param>
        /// <param name="packageId">The newest enabled version of the script, or null for a workflow or a script no version of which can run.</param>
        /// <param name="version">The newest enabled version, or null when none can run.</param>
        /// <param name="differences">What differs from the last time; empty when the setup may start at once.</param>
        /// <param name="lastRunAt">When the last run started, or null.</param>
        /// <param name="lastRunFinishedAt">When it ended, or null.</param>
        /// <param name="lastJobStatus">The state of the last job, or null.</param>
        /// <param name="lastWorkflowStatus">The state of the last workflow, or null.</param>
        public NodeRunSetupResult(
            NodeRunSetup? nodeRunSetup,
            Guid? packageId,
            string? version,
            IEnumerable<NodeRunSetupDifference>? differences,
            DateTimeOffset? lastRunAt,
            DateTimeOffset? lastRunFinishedAt,
            NodeJobStatus? lastJobStatus,
            NodeWorkflowStatus? lastWorkflowStatus)
            : base()
        {
            this.nodeRunSetup = Core.Query.Clone(nodeRunSetup);
            this.packageId = packageId;
            this.version = version;
            this.differences = Core.Query.CloneAndFilterNulls(differences);
            this.lastRunAt = lastRunAt;
            this.lastRunFinishedAt = lastRunFinishedAt;
            this.lastJobStatus = lastJobStatus;
            this.lastWorkflowStatus = lastWorkflowStatus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunSetupResult">The instance to copy, or null for an empty instance.</param>
        public NodeRunSetupResult(NodeRunSetupResult? nodeRunSetupResult)
            : base(nodeRunSetupResult)
        {
            if (nodeRunSetupResult is not null)
            {
                nodeRunSetup = Core.Query.Clone(nodeRunSetupResult.nodeRunSetup);
                packageId = nodeRunSetupResult.packageId;
                version = nodeRunSetupResult.version;
                differences = Core.Query.CloneAndFilterNulls(nodeRunSetupResult.differences);
                lastRunAt = nodeRunSetupResult.lastRunAt;
                lastRunFinishedAt = nodeRunSetupResult.lastRunFinishedAt;
                lastJobStatus = nodeRunSetupResult.lastJobStatus;
                lastWorkflowStatus = nodeRunSetupResult.lastWorkflowStatus;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunSetupResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the setup.
        /// </summary>
        [JsonIgnore]
        public NodeRunSetup? NodeRunSetup => Core.Query.Clone(nodeRunSetup);

        /// <summary>
        /// Gets the newest enabled version of the script, or null for a workflow or a script no version of which can run.
        /// </summary>
        [JsonIgnore]
        public Guid? PackageId => packageId;

        /// <summary>
        /// Gets the newest enabled version, or null when none can run.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets what differs from the last time; empty when the setup may start at once.
        /// </summary>
        [JsonIgnore]
        public List<NodeRunSetupDifference>? Differences => Core.Query.CloneAndFilterNulls(differences);

        /// <summary>
        /// Gets when the last run started, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? LastRunAt => lastRunAt;

        /// <summary>
        /// Gets when the last run ended, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? LastRunFinishedAt => lastRunFinishedAt;

        /// <summary>
        /// Gets the state of the last job, or null.
        /// </summary>
        [JsonIgnore]
        public NodeJobStatus? LastJobStatus => lastJobStatus;

        /// <summary>
        /// Gets the state of the last workflow, or null.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowStatus? LastWorkflowStatus => lastWorkflowStatus;
    }
}
