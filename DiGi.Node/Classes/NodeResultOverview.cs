using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// How the stored results of the buildings of one county part compare with what they would be calculated from today (25 §4.3): the answer of <c>GET node/user/results/overview</c>.
    /// <para>A building counts once, by the radius that needs the most: missing before changed, changed before unknown age.</para>
    /// </summary>
    public class NodeResultOverview : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(UpToDateCount))]
        private readonly int upToDateCount;

        [JsonInclude, JsonPropertyName(nameof(ChangedCount))]
        private readonly int changedCount;

        [JsonInclude, JsonPropertyName(nameof(MissingCount))]
        private readonly int missingCount;

        [JsonInclude, JsonPropertyName(nameof(UnknownAgeCount))]
        private readonly int unknownAgeCount;

        [JsonInclude, JsonPropertyName(nameof(ComputedAt))]
        private readonly DateTimeOffset computedAt;

        [JsonInclude, JsonPropertyName(nameof(IsSharedDataWriter))]
        private readonly bool isSharedDataWriter;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeResultOverview"/> class.
        /// </summary>
        /// <param name="countyId">The id of the county part.</param>
        /// <param name="upToDateCount">The buildings whose stored results are up to date.</param>
        /// <param name="changedCount">The buildings that changed, or whose surroundings changed.</param>
        /// <param name="missingCount">The buildings never calculated at some radius.</param>
        /// <param name="unknownAgeCount">The buildings with a stored result whose age cannot be told.</param>
        /// <param name="computedAt">When the comparison was made.</param>
        /// <param name="isSharedDataWriter">The answer whether results of a run of the caller are stored as shared results (D99). Otherwise they stay private.</param>
        public NodeResultOverview(int countyId, int upToDateCount, int changedCount, int missingCount, int unknownAgeCount, DateTimeOffset computedAt, bool isSharedDataWriter)
            : base()
        {
            this.countyId = countyId;
            this.upToDateCount = upToDateCount;
            this.changedCount = changedCount;
            this.missingCount = missingCount;
            this.unknownAgeCount = unknownAgeCount;
            this.computedAt = computedAt;
            this.isSharedDataWriter = isSharedDataWriter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeResultOverview"/> class by copying another.
        /// </summary>
        /// <param name="nodeResultOverview">The overview to copy.</param>
        public NodeResultOverview(NodeResultOverview? nodeResultOverview)
            : base(nodeResultOverview)
        {
            if (nodeResultOverview is not null)
            {
                countyId = nodeResultOverview.countyId;
                upToDateCount = nodeResultOverview.upToDateCount;
                changedCount = nodeResultOverview.changedCount;
                missingCount = nodeResultOverview.missingCount;
                unknownAgeCount = nodeResultOverview.unknownAgeCount;
                computedAt = nodeResultOverview.computedAt;
                isSharedDataWriter = nodeResultOverview.isSharedDataWriter;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeResultOverview"/> class from JSON.
        /// </summary>
        /// <param name="jsonObject">The JSON object.</param>
        public NodeResultOverview(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the county part.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the buildings whose stored results are up to date.
        /// </summary>
        [JsonIgnore]
        public int UpToDateCount => upToDateCount;

        /// <summary>
        /// Gets the buildings that changed, or whose surroundings changed.
        /// </summary>
        [JsonIgnore]
        public int ChangedCount => changedCount;

        /// <summary>
        /// Gets the buildings never calculated at some radius.
        /// </summary>
        [JsonIgnore]
        public int MissingCount => missingCount;

        /// <summary>
        /// Gets the buildings with a stored result whose age cannot be told.
        /// </summary>
        [JsonIgnore]
        public int UnknownAgeCount => unknownAgeCount;

        /// <summary>
        /// Gets when the comparison was made.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset ComputedAt => computedAt;

        /// <summary>
        /// Gets the answer whether results of a run of the caller are stored as shared results.
        /// </summary>
        [JsonIgnore]
        public bool IsSharedDataWriter => isSharedDataWriter;
    }
}
