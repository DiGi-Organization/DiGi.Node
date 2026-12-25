using Npgsql;
using System;
using System.Text.Json.Nodes;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Builds the contract <see cref="DiGi.Node.Classes.NodeJob"/> from the current row of <c>SELECT * FROM node.job</c>.
        /// </summary>
        /// <param name="npgsqlDataReader">The reader positioned on the row, or null.</param>
        /// <param name="now">The time of the database, to give a claim whose lease ran out its derived status; or null to keep the stored status.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <returns>The new instance, or null without a reader.</returns>
        public static DiGi.Node.Classes.NodeJob? NodeJob(this NpgsqlDataReader? npgsqlDataReader, DateTimeOffset? now = null, DateTimeOffset? graceEndsAt = null)
        {
            if (npgsqlDataReader is null)
            {
                return null;
            }

            DiGi.Node.Classes.NodeJob result = new(
                (Guid)npgsqlDataReader["id"],
                (int)npgsqlDataReader["user_id"],
                (string)npgsqlDataReader["email"],
                (Guid)npgsqlDataReader["package_id"],
                null,
                (DiGi.Node.Enums.NodeJobTarget)(short)npgsqlDataReader["target"],
                npgsqlDataReader["node_id"] as Guid?,
                npgsqlDataReader["request_id"] as Guid?,
                npgsqlDataReader["claimed_node_id"] as Guid?,
                npgsqlDataReader["claim_id"] as Guid?,
                npgsqlDataReader["input"] as string,
                npgsqlDataReader["memory_limit_mib"] as int?,
                (DiGi.Node.Enums.NodeJobStatus)(short)npgsqlDataReader["status"],
                (DiGi.Node.Enums.NodeJobReason)(short)npgsqlDataReader["reason"],
                npgsqlDataReader["progress_current"] as long?,
                npgsqlDataReader["progress_total"] as long?,
                npgsqlDataReader["progress_message"] as string,
                (int)npgsqlDataReader["attempts"],
                npgsqlDataReader["checkpoint"] as string,
                (int)npgsqlDataReader["checkpoint_seq"],
                npgsqlDataReader["result"] as string,
                npgsqlDataReader["error_type"] as string,
                npgsqlDataReader["error_message"] as string,
                npgsqlDataReader["claimed_at"] is DateTime claimedAt ? new DateTimeOffset(claimedAt) : null,
                npgsqlDataReader["interrupted_at"] is DateTime interruptedAt ? new DateTimeOffset(interruptedAt) : null,
                new DateTimeOffset((DateTime)npgsqlDataReader["created_at"]),
                npgsqlDataReader["started_at"] is DateTime startedAt ? new DateTimeOffset(startedAt) : null,
                npgsqlDataReader["finished_at"] is DateTime finishedAt ? new DateTimeOffset(finishedAt) : null,
                (bool)npgsqlDataReader["finished_late"],
                (DiGi.Node.Enums.NodeJobCreator)(short)npgsqlDataReader["created_by"],
                NodeJobPermission(npgsqlDataReader["permission"] as string),
                NodeRunEstimate(npgsqlDataReader["estimate"] as string));

            if (now is null)
            {
                return result;
            }

            // A claim whose lease ran out reads as its derived status before the sweep stores it (05 §3).
            DiGi.Node.Enums.NodeJobStatus nodeJobStatus = DiGi.Node.Query.NodeJobStatus(result, now.Value, (int)DiGi.Node.Constants.Duration.Lease.TotalSeconds, graceEndsAt);
            if (nodeJobStatus == result.Status)
            {
                return result;
            }

            JsonObject jsonObject = result.ToJsonObject()!;
            jsonObject[nameof(DiGi.Node.Classes.NodeJob.Status)] = (int)nodeJobStatus;

            return new DiGi.Node.Classes.NodeJob(jsonObject);
        }
    }
}