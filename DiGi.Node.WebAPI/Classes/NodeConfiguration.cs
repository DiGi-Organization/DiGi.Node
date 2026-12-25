using DiGi.Core.Classes;
using DiGi.Node.WebAPI.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The settings of the DiGi Node web API, read from Node.json.
    /// </summary>
    public class NodeConfiguration : SerializableObject, INodeWebAPISerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Enabled))]
        private readonly bool enabled;

        [JsonInclude, JsonPropertyName(nameof(OperatorUserIds))]
        private readonly List<int>? operatorUserIds;

        [JsonInclude, JsonPropertyName(nameof(ProblemReportAddress))]
        private readonly string? problemReportAddress;

        [JsonInclude, JsonPropertyName(nameof(MinimumWindowsBuild))]
        private readonly int? minimumWindowsBuild;

        [JsonInclude, JsonPropertyName(nameof(MinimumVersion))]
        private readonly string? minimumVersion;

        [JsonInclude, JsonPropertyName(nameof(NextMinimumVersion))]
        private readonly string? nextMinimumVersion;

        [JsonInclude, JsonPropertyName(nameof(NextMinimumVersionAt))]
        private readonly DateTimeOffset? nextMinimumVersionAt;

        [JsonInclude, JsonPropertyName(nameof(ReleasesDirectory))]
        private readonly string? releasesDirectory;

        [JsonInclude, JsonPropertyName(nameof(SolverVersion))]
        private readonly int? solverVersion;

        [JsonInclude, JsonPropertyName(nameof(ArtifactsDirectory))]
        private readonly string? artifactsDirectory;

        [JsonInclude, JsonPropertyName(nameof(WorkflowsDirectory))]
        private readonly string? workflowsDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConfiguration"/> class.
        /// </summary>
        /// <param name="enabled">The kill switch; false switches every node feature off.</param>
        /// <param name="operatorUserIds">The account ids that receive operator alarms.</param>
        /// <param name="problemReportAddress">The address problems are reported to.</param>
        /// <param name="minimumWindowsBuild">The minimum Windows build the node runs on.</param>
        /// <param name="minimumVersion">The minimum version of the node that is still supported.</param>
        /// <param name="nextMinimumVersion">The version the minimum version is raised to.</param>
        /// <param name="nextMinimumVersionAt">The date and time the minimum version is raised at.</param>
        /// <param name="releasesDirectory">The folder of the published releases, absolute or relative to the folder of the extension.</param>
        /// <param name="solverVersion">The solver version the server checks results with, or null to leave the solver versions alone.</param>
        /// <param name="artifactsDirectory">The folder of the artifacts, absolute or relative to the folder of the extension, or null to take and give none.</param>
        /// <param name="workflowsDirectory">The folder of the signed workflow definitions, absolute or relative to the folder of the extension, or null to offer none.</param>
        public NodeConfiguration(
            bool enabled,
            IEnumerable<int>? operatorUserIds,
            string? problemReportAddress,
            int? minimumWindowsBuild,
            string? minimumVersion,
            string? nextMinimumVersion,
            DateTimeOffset? nextMinimumVersionAt,
            string? releasesDirectory,
            int? solverVersion = null,
            string? artifactsDirectory = null,
            string? workflowsDirectory = null)
            : base()
        {
            this.enabled = enabled;
            this.operatorUserIds = operatorUserIds is null ? null : [.. operatorUserIds];
            this.problemReportAddress = problemReportAddress;
            this.minimumWindowsBuild = minimumWindowsBuild;
            this.minimumVersion = minimumVersion;
            this.nextMinimumVersion = nextMinimumVersion;
            this.nextMinimumVersionAt = nextMinimumVersionAt;
            this.releasesDirectory = releasesDirectory;
            this.solverVersion = solverVersion;
            this.artifactsDirectory = artifactsDirectory;
            this.workflowsDirectory = workflowsDirectory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConfiguration"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeConfiguration">The instance to copy, or null for an empty instance.</param>
        public NodeConfiguration(NodeConfiguration? nodeConfiguration)
            : base(nodeConfiguration)
        {
            if (nodeConfiguration is not null)
            {
                enabled = nodeConfiguration.enabled;
                operatorUserIds = nodeConfiguration.operatorUserIds is null ? null : [.. nodeConfiguration.operatorUserIds];
                problemReportAddress = nodeConfiguration.problemReportAddress;
                minimumWindowsBuild = nodeConfiguration.minimumWindowsBuild;
                minimumVersion = nodeConfiguration.minimumVersion;
                nextMinimumVersion = nodeConfiguration.nextMinimumVersion;
                nextMinimumVersionAt = nodeConfiguration.nextMinimumVersionAt;
                releasesDirectory = nodeConfiguration.releasesDirectory;
                solverVersion = nodeConfiguration.solverVersion;
                artifactsDirectory = nodeConfiguration.artifactsDirectory;
                workflowsDirectory = nodeConfiguration.workflowsDirectory;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConfiguration"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeConfiguration(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the kill switch; false switches every node feature off.
        /// </summary>
        [JsonIgnore]
        public bool Enabled => enabled;

        /// <summary>
        /// Gets the account ids that receive operator alarms, as a new list copy.
        /// </summary>
        [JsonIgnore]
        public List<int>? OperatorUserIds => operatorUserIds is null ? null : [.. operatorUserIds];

        /// <summary>
        /// Gets the address problems are reported to.
        /// </summary>
        [JsonIgnore]
        public string? ProblemReportAddress => problemReportAddress;

        /// <summary>
        /// Gets the minimum Windows build the node runs on.
        /// </summary>
        [JsonIgnore]
        public int? MinimumWindowsBuild => minimumWindowsBuild;

        /// <summary>
        /// Gets the minimum version of the node that is still supported.
        /// </summary>
        [JsonIgnore]
        public string? MinimumVersion => minimumVersion;

        /// <summary>
        /// Gets the version the minimum version is raised to.
        /// </summary>
        [JsonIgnore]
        public string? NextMinimumVersion => nextMinimumVersion;

        /// <summary>
        /// Gets the date and time the minimum version is raised at.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? NextMinimumVersionAt => nextMinimumVersionAt;

        /// <summary>
        /// Gets the folder of the published releases, absolute or relative to the folder of the extension.
        /// </summary>
        [JsonIgnore]
        public string? ReleasesDirectory => releasesDirectory;

        /// <summary>
        /// Gets the solver version the server checks results with, or null for the version of the solver the server was built with. A system package made for another version is disabled when the service sees it (D102, 06 §5.1).
        /// </summary>
        [JsonIgnore]
        public int? SolverVersion => solverVersion;

        /// <summary>
        /// Gets the folder of the artifacts, absolute or relative to the folder of the extension, or null to take and give none (18 §4.2). It belongs outside the folder of the service, which a deployment replaces.
        /// </summary>
        [JsonIgnore]
        public string? ArtifactsDirectory => artifactsDirectory;

        /// <summary>
        /// Gets the folder of the signed workflow definitions, absolute or relative to the folder of the extension, or null to offer none (18 §5.6).
        /// </summary>
        [JsonIgnore]
        public string? WorkflowsDirectory => workflowsDirectory;
    }
}