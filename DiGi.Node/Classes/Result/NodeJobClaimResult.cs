using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A job given to a machine.
    /// </summary>
    public class NodeJobClaimResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(LeaseSeconds))]
        private readonly int leaseSeconds;

        [JsonInclude, JsonPropertyName(nameof(ResumeWindowSeconds))]
        private readonly int resumeWindowSeconds;

        [JsonInclude, JsonPropertyName(nameof(ResumeLimitSeconds))]
        private readonly int resumeLimitSeconds;

        [JsonInclude, JsonPropertyName(nameof(JobOwner))]
        private readonly NodeJobOwner? jobOwner;

        [JsonInclude, JsonPropertyName(nameof(CheckpointJson))]
        private readonly string? checkpointJson;

        [JsonInclude, JsonPropertyName(nameof(CheckpointSeq))]
        private readonly int checkpointSeq;

        [JsonInclude, JsonPropertyName(nameof(Attempt))]
        private readonly int attempt;

        [JsonInclude, JsonPropertyName(nameof(Package))]
        private readonly NodePackageReference? package;

        [JsonInclude, JsonPropertyName(nameof(InputJson))]
        private readonly string? inputJson;

        [JsonInclude, JsonPropertyName(nameof(Capabilities))]
        private readonly List<string>? capabilities;

        [JsonInclude, JsonPropertyName(nameof(JobToken))]
        private readonly string? jobToken;

        [JsonInclude, JsonPropertyName(nameof(JobTokenExpiresAt))]
        private readonly DateTimeOffset? jobTokenExpiresAt;

        [JsonInclude, JsonPropertyName(nameof(Execution))]
        private readonly PackageExecution? execution;

        [JsonInclude, JsonPropertyName(nameof(Limits))]
        private readonly NodeJobLimits? limits;

        [JsonInclude, JsonPropertyName(nameof(Reservation))]
        private readonly NodeJobReservation? reservation;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobClaimResult"/> class.
        /// </summary>
        /// <param name="jobId">The id of the job.</param>
        /// <param name="claimId">The id of the claim.</param>
        /// <param name="leaseSeconds">The number of seconds the claim stays valid without progress.</param>
        /// <param name="resumeWindowSeconds">The number of seconds an interrupted job waits for its machine only.</param>
        /// <param name="resumeLimitSeconds">The number of seconds after which an interrupted job cannot be resumed.</param>
        /// <param name="jobOwner">The account the job belongs to.</param>
        /// <param name="checkpointJson">The checkpoint to start from, or null.</param>
        /// <param name="checkpointSeq">The number of the checkpoint.</param>
        /// <param name="attempt">The number of this attempt.</param>
        /// <param name="package">The package to run.</param>
        /// <param name="inputJson">The input of the job.</param>
        /// <param name="capabilities">What the job may do.</param>
        /// <param name="jobToken">The token of the job.</param>
        /// <param name="jobTokenExpiresAt">The time the token expires.</param>
        /// <param name="execution">How the job may be run again.</param>
        /// <param name="limits">The limits of the job.</param>
        /// <param name="reservation">What the job reserves.</param>
        public NodeJobClaimResult(
            Guid jobId,
            Guid claimId,
            int leaseSeconds,
            int resumeWindowSeconds,
            int resumeLimitSeconds,
            NodeJobOwner? jobOwner,
            string? checkpointJson,
            int checkpointSeq,
            int attempt,
            NodePackageReference? package,
            string? inputJson,
            IEnumerable<string>? capabilities,
            string? jobToken,
            DateTimeOffset? jobTokenExpiresAt,
            PackageExecution? execution,
            NodeJobLimits? limits,
            NodeJobReservation? reservation)
            : base()
        {
            this.jobId = jobId;
            this.claimId = claimId;
            this.leaseSeconds = leaseSeconds;
            this.resumeWindowSeconds = resumeWindowSeconds;
            this.resumeLimitSeconds = resumeLimitSeconds;
            this.jobOwner = Core.Query.Clone(jobOwner);
            this.checkpointJson = checkpointJson;
            this.checkpointSeq = checkpointSeq;
            this.attempt = attempt;
            this.package = Core.Query.Clone(package);
            this.inputJson = inputJson;
            this.capabilities = capabilities is null ? null : [.. capabilities];
            this.jobToken = jobToken;
            this.jobTokenExpiresAt = jobTokenExpiresAt;
            this.execution = Core.Query.Clone(execution);
            this.limits = Core.Query.Clone(limits);
            this.reservation = Core.Query.Clone(reservation);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobClaimResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobClaimResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobClaimResult(NodeJobClaimResult? nodeJobClaimResult)
            : base(nodeJobClaimResult)
        {
            if (nodeJobClaimResult is not null)
            {
                jobId = nodeJobClaimResult.jobId;
                claimId = nodeJobClaimResult.claimId;
                leaseSeconds = nodeJobClaimResult.leaseSeconds;
                resumeWindowSeconds = nodeJobClaimResult.resumeWindowSeconds;
                resumeLimitSeconds = nodeJobClaimResult.resumeLimitSeconds;
                jobOwner = Core.Query.Clone(nodeJobClaimResult.jobOwner);
                checkpointJson = nodeJobClaimResult.checkpointJson;
                checkpointSeq = nodeJobClaimResult.checkpointSeq;
                attempt = nodeJobClaimResult.attempt;
                package = Core.Query.Clone(nodeJobClaimResult.package);
                inputJson = nodeJobClaimResult.inputJson;
                capabilities = nodeJobClaimResult.capabilities is null ? null : [.. nodeJobClaimResult.capabilities];
                jobToken = nodeJobClaimResult.jobToken;
                jobTokenExpiresAt = nodeJobClaimResult.jobTokenExpiresAt;
                execution = Core.Query.Clone(nodeJobClaimResult.execution);
                limits = Core.Query.Clone(nodeJobClaimResult.limits);
                reservation = Core.Query.Clone(nodeJobClaimResult.reservation);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobClaimResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobClaimResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the job.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the id of the claim.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets the number of seconds the claim stays valid without progress.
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
        /// Gets the account the job belongs to.
        /// </summary>
        [JsonIgnore]
        public NodeJobOwner? JobOwner => Core.Query.Clone(jobOwner);

        /// <summary>
        /// Gets the checkpoint to start from, or null.
        /// </summary>
        [JsonIgnore]
        public string? CheckpointJson => checkpointJson;

        /// <summary>
        /// Gets the number of the checkpoint.
        /// </summary>
        [JsonIgnore]
        public int CheckpointSeq => checkpointSeq;

        /// <summary>
        /// Gets the number of this attempt.
        /// </summary>
        [JsonIgnore]
        public int Attempt => attempt;

        /// <summary>
        /// Gets the package to run.
        /// </summary>
        [JsonIgnore]
        public NodePackageReference? Package => Core.Query.Clone(package);

        /// <summary>
        /// Gets the input of the job.
        /// </summary>
        [JsonIgnore]
        public string? InputJson => inputJson;

        /// <summary>
        /// Gets what the job may do.
        /// </summary>
        [JsonIgnore]
        public List<string>? Capabilities => capabilities is null ? null : [.. capabilities];

        /// <summary>
        /// Gets the token of the job.
        /// </summary>
        [JsonIgnore]
        public string? JobToken => jobToken;

        /// <summary>
        /// Gets the time the token expires.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? JobTokenExpiresAt => jobTokenExpiresAt;

        /// <summary>
        /// Gets how the job may be run again.
        /// </summary>
        [JsonIgnore]
        public PackageExecution? Execution => Core.Query.Clone(execution);

        /// <summary>
        /// Gets the limits of the job.
        /// </summary>
        [JsonIgnore]
        public NodeJobLimits? Limits => Core.Query.Clone(limits);

        /// <summary>
        /// Gets what the job reserves.
        /// </summary>
        [JsonIgnore]
        public NodeJobReservation? Reservation => Core.Query.Clone(reservation);
    }
}