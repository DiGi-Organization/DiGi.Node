using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer to a heartbeat.
    /// </summary>
    public class NodeHeartbeatResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobAvailable))]
        private readonly bool jobAvailable;

        [JsonInclude, JsonPropertyName(nameof(NodeJobCancellations))]
        private readonly List<NodeJobCancellation>? nodeJobCancellations;

        [JsonInclude, JsonPropertyName(nameof(MinimumVersion))]
        private readonly string? minimumVersion;

        [JsonInclude, JsonPropertyName(nameof(LatestVersion))]
        private readonly string? latestVersion;

        [JsonInclude, JsonPropertyName(nameof(MinimumWindowsBuild))]
        private readonly int? minimumWindowsBuild;

        [JsonInclude, JsonPropertyName(nameof(NextMinimumVersion))]
        private readonly string? nextMinimumVersion;

        [JsonInclude, JsonPropertyName(nameof(NextMinimumVersionAt))]
        private readonly DateTimeOffset? nextMinimumVersionAt;

        [JsonInclude, JsonPropertyName(nameof(ProblemReportAddress))]
        private readonly string? problemReportAddress;

        [JsonInclude, JsonPropertyName(nameof(NextHeartbeatSeconds))]
        private readonly int nextHeartbeatSeconds;

        [JsonInclude, JsonPropertyName(nameof(MaxWaitSeconds))]
        private readonly int maxWaitSeconds;

        [JsonInclude, JsonPropertyName(nameof(DisplayName))]
        private readonly string? displayName;

        [JsonInclude, JsonPropertyName(nameof(KeyListSerial))]
        private readonly int keyListSerial;

        [JsonInclude, JsonPropertyName(nameof(AccessSerial))]
        private readonly long accessSerial;

        [JsonInclude, JsonPropertyName(nameof(EventSerial))]
        private readonly long eventSerial;

        [JsonInclude, JsonPropertyName(nameof(LeaseSeconds))]
        private readonly int leaseSeconds;

        [JsonInclude, JsonPropertyName(nameof(ResumeWindowSeconds))]
        private readonly int resumeWindowSeconds;

        [JsonInclude, JsonPropertyName(nameof(ResumeLimitSeconds))]
        private readonly int resumeLimitSeconds;

        [JsonInclude, JsonPropertyName(nameof(SpecificationRequested))]
        private readonly bool specificationRequested;

        [JsonInclude, JsonPropertyName(nameof(ConsentRequested))]
        private readonly bool consentRequested;

        [JsonInclude, JsonPropertyName(nameof(Code))]
        private readonly string? code;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatResult"/> class.
        /// </summary>
        /// <param name="jobAvailable">The answer whether there is a job the machine could claim.</param>
        /// <param name="nodeJobCancellations">The jobs the machine must stop.</param>
        /// <param name="minimumVersion">The lowest tray version that gets jobs.</param>
        /// <param name="latestVersion">The newest released tray version.</param>
        /// <param name="minimumWindowsBuild">The lowest Windows build that gets jobs.</param>
        /// <param name="nextMinimumVersion">The announced next minimum version.</param>
        /// <param name="nextMinimumVersionAt">The time the next minimum version applies.</param>
        /// <param name="problemReportAddress">Where problems are reported.</param>
        /// <param name="nextHeartbeatSeconds">The number of seconds to the next heartbeat of an idle machine.</param>
        /// <param name="maxWaitSeconds">The longest time a heartbeat may be held, zero to poll.</param>
        /// <param name="displayName">The name of the machine as the server holds it.</param>
        /// <param name="keyListSerial">The serial of the current server key list.</param>
        /// <param name="accessSerial">The serial of the access grants of the machine.</param>
        /// <param name="eventSerial">The serial of the events about the machine.</param>
        /// <param name="leaseSeconds">The number of seconds a claim stays valid without progress.</param>
        /// <param name="resumeWindowSeconds">The number of seconds an interrupted job waits for its machine only.</param>
        /// <param name="resumeLimitSeconds">The number of seconds after which an interrupted job cannot be resumed.</param>
        /// <param name="specificationRequested">The answer whether the server asks for the specification.</param>
        /// <param name="consentRequested">The answer whether the server asks for the signed consent again.</param>
        /// <param name="code">The reason no job is given, for example that the node service is disabled, or null.</param>
        public NodeHeartbeatResult(
            bool jobAvailable,
            IEnumerable<NodeJobCancellation>? nodeJobCancellations,
            string? minimumVersion,
            string? latestVersion,
            int? minimumWindowsBuild,
            string? nextMinimumVersion,
            DateTimeOffset? nextMinimumVersionAt,
            string? problemReportAddress,
            int nextHeartbeatSeconds,
            int maxWaitSeconds,
            string? displayName,
            int keyListSerial,
            long accessSerial,
            long eventSerial,
            int leaseSeconds,
            int resumeWindowSeconds,
            int resumeLimitSeconds,
            bool specificationRequested,
            bool consentRequested,
            string? code)
            : base()
        {
            this.jobAvailable = jobAvailable;
            this.nodeJobCancellations = Core.Query.CloneAndFilterNulls(nodeJobCancellations);
            this.minimumVersion = minimumVersion;
            this.latestVersion = latestVersion;
            this.minimumWindowsBuild = minimumWindowsBuild;
            this.nextMinimumVersion = nextMinimumVersion;
            this.nextMinimumVersionAt = nextMinimumVersionAt;
            this.problemReportAddress = problemReportAddress;
            this.nextHeartbeatSeconds = nextHeartbeatSeconds;
            this.maxWaitSeconds = maxWaitSeconds;
            this.displayName = displayName;
            this.keyListSerial = keyListSerial;
            this.accessSerial = accessSerial;
            this.eventSerial = eventSerial;
            this.leaseSeconds = leaseSeconds;
            this.resumeWindowSeconds = resumeWindowSeconds;
            this.resumeLimitSeconds = resumeLimitSeconds;
            this.specificationRequested = specificationRequested;
            this.consentRequested = consentRequested;
            this.code = code;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeHeartbeatResult">The instance to copy, or null for an empty instance.</param>
        public NodeHeartbeatResult(NodeHeartbeatResult? nodeHeartbeatResult)
            : base(nodeHeartbeatResult)
        {
            if (nodeHeartbeatResult is not null)
            {
                jobAvailable = nodeHeartbeatResult.jobAvailable;
                nodeJobCancellations = Core.Query.CloneAndFilterNulls(nodeHeartbeatResult.nodeJobCancellations);
                minimumVersion = nodeHeartbeatResult.minimumVersion;
                latestVersion = nodeHeartbeatResult.latestVersion;
                minimumWindowsBuild = nodeHeartbeatResult.minimumWindowsBuild;
                nextMinimumVersion = nodeHeartbeatResult.nextMinimumVersion;
                nextMinimumVersionAt = nodeHeartbeatResult.nextMinimumVersionAt;
                problemReportAddress = nodeHeartbeatResult.problemReportAddress;
                nextHeartbeatSeconds = nodeHeartbeatResult.nextHeartbeatSeconds;
                maxWaitSeconds = nodeHeartbeatResult.maxWaitSeconds;
                displayName = nodeHeartbeatResult.displayName;
                keyListSerial = nodeHeartbeatResult.keyListSerial;
                accessSerial = nodeHeartbeatResult.accessSerial;
                eventSerial = nodeHeartbeatResult.eventSerial;
                leaseSeconds = nodeHeartbeatResult.leaseSeconds;
                resumeWindowSeconds = nodeHeartbeatResult.resumeWindowSeconds;
                resumeLimitSeconds = nodeHeartbeatResult.resumeLimitSeconds;
                specificationRequested = nodeHeartbeatResult.specificationRequested;
                consentRequested = nodeHeartbeatResult.consentRequested;
                code = nodeHeartbeatResult.code;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeHeartbeatResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether there is a job the machine could claim.
        /// </summary>
        [JsonIgnore]
        public bool JobAvailable => jobAvailable;

        /// <summary>
        /// Gets the jobs the machine must stop.
        /// </summary>
        [JsonIgnore]
        public List<NodeJobCancellation>? NodeJobCancellations => Core.Query.CloneAndFilterNulls(nodeJobCancellations);

        /// <summary>
        /// Gets the lowest tray version that gets jobs.
        /// </summary>
        [JsonIgnore]
        public string? MinimumVersion => minimumVersion;

        /// <summary>
        /// Gets the newest released tray version.
        /// </summary>
        [JsonIgnore]
        public string? LatestVersion => latestVersion;

        /// <summary>
        /// Gets the lowest Windows build that gets jobs.
        /// </summary>
        [JsonIgnore]
        public int? MinimumWindowsBuild => minimumWindowsBuild;

        /// <summary>
        /// Gets the announced next minimum version.
        /// </summary>
        [JsonIgnore]
        public string? NextMinimumVersion => nextMinimumVersion;

        /// <summary>
        /// Gets the time the next minimum version applies.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? NextMinimumVersionAt => nextMinimumVersionAt;

        /// <summary>
        /// Gets where problems are reported.
        /// </summary>
        [JsonIgnore]
        public string? ProblemReportAddress => problemReportAddress;

        /// <summary>
        /// Gets the number of seconds to the next heartbeat of an idle machine.
        /// </summary>
        [JsonIgnore]
        public int NextHeartbeatSeconds => nextHeartbeatSeconds;

        /// <summary>
        /// Gets the longest time a heartbeat may be held, zero to poll.
        /// </summary>
        [JsonIgnore]
        public int MaxWaitSeconds => maxWaitSeconds;

        /// <summary>
        /// Gets the name of the machine as the server holds it.
        /// </summary>
        [JsonIgnore]
        public string? DisplayName => displayName;

        /// <summary>
        /// Gets the serial of the current server key list.
        /// </summary>
        [JsonIgnore]
        public int KeyListSerial => keyListSerial;

        /// <summary>
        /// Gets the serial of the access grants of the machine.
        /// </summary>
        [JsonIgnore]
        public long AccessSerial => accessSerial;

        /// <summary>
        /// Gets the serial of the events about the machine.
        /// </summary>
        [JsonIgnore]
        public long EventSerial => eventSerial;

        /// <summary>
        /// Gets the number of seconds a claim stays valid without progress.
        /// </summary>
        [JsonIgnore]
        public int LeaseSeconds => leaseSeconds;

        /// <summary>
        /// Gets the number of seconds an interrupted job waits for its machine only.
        /// </summary>
        [JsonIgnore]
        public int ResumeWindowSeconds => resumeWindowSeconds;

        /// <summary>
        /// Gets the number of seconds after which an interrupted job cannot be resumed.
        /// </summary>
        [JsonIgnore]
        public int ResumeLimitSeconds => resumeLimitSeconds;

        /// <summary>
        /// Gets the answer whether the server asks for the specification.
        /// </summary>
        [JsonIgnore]
        public bool SpecificationRequested => specificationRequested;

        /// <summary>
        /// Gets the answer whether the server asks for the signed consent again.
        /// </summary>
        [JsonIgnore]
        public bool ConsentRequested => consentRequested;

        /// <summary>
        /// Gets the reason no job is given, for example that the node service is disabled, or null.
        /// </summary>
        [JsonIgnore]
        public string? Code => code;
    }
}