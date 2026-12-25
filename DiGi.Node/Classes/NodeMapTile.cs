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
    /// One finished job of a map: its state and its buildings.
    /// </summary>
    public class NodeMapTile : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeJobStatus status;

        [JsonInclude, JsonPropertyName(nameof(Rows))]
        private readonly List<NodeMapRow>? rows;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapTile"/> class.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobStatus">The terminal status of the job.</param>
        /// <param name="nodeMapRows">Its buildings, or null when its files are no longer stored.</param>
        public NodeMapTile(Guid jobId, NodeJobStatus nodeJobStatus, IEnumerable<NodeMapRow>? nodeMapRows)
            : base()
        {
            this.jobId = jobId;
            status = nodeJobStatus;
            rows = Core.Query.CloneAndFilterNulls(nodeMapRows);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapTile"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeMapTile">The instance to copy.</param>
        public NodeMapTile(NodeMapTile? nodeMapTile)
            : base(nodeMapTile)
        {
            if (nodeMapTile is not null)
            {
                jobId = nodeMapTile.jobId;
                status = nodeMapTile.status;
                rows = Core.Query.CloneAndFilterNulls(nodeMapTile.rows);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapTile"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeMapTile(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the terminal status of the job. A job that succeeded has a value for each of its rows; any other has none.
        /// </summary>
        [JsonIgnore]
        public NodeJobStatus Status => status;

        /// <summary>
        /// Gets the buildings, or null when the files of the job are no longer stored.
        /// </summary>
        [JsonIgnore]
        public List<NodeMapRow>? Rows => Core.Query.CloneAndFilterNulls(rows);
    }
}
