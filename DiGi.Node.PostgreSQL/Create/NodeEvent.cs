using Npgsql;
using System;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Builds the contract <see cref="DiGi.Node.Classes.NodeEvent"/> from the current row of a select of <c>node.event</c> with the columns <c>id</c>, <c>type</c>, <c>severity</c>, <c>actor</c>, <c>node_id</c>, <c>job_id</c>, <c>workflow_id</c>, <c>data_text</c> (the data as text), <c>created_at</c>, <c>read_at</c> and <c>resolved_at</c>. The sentence is rendered from the type and the data by <see cref="DiGi.Node.Query.NodeEventText"/>.
        /// </summary>
        /// <param name="npgsqlDataReader">The reader positioned on the row, or null.</param>
        /// <param name="forMachine">True to build the event as the machine may see it: without its data, without the read and resolved times, which belong to the account that is told (04 §3, 17 §7.3).</param>
        /// <returns>The new instance, or null without a reader.</returns>
        public static DiGi.Node.Classes.NodeEvent? NodeEvent(this NpgsqlDataReader? npgsqlDataReader, bool forMachine = false)
        {
            if (npgsqlDataReader is null)
            {
                return null;
            }

            DiGi.Node.Enums.NodeEventType nodeEventType = (DiGi.Node.Enums.NodeEventType)(short)npgsqlDataReader["type"];
            DiGi.Node.Enums.NodeEventActor nodeEventActor = (DiGi.Node.Enums.NodeEventActor)(short)npgsqlDataReader["actor"];
            string? dataText = npgsqlDataReader["data_text"] as string;

            return new DiGi.Node.Classes.NodeEvent(
                (Guid)npgsqlDataReader["id"],
                nodeEventType,
                (DiGi.Node.Enums.NodeEventSeverity)(short)npgsqlDataReader["severity"],
                nodeEventActor,
                npgsqlDataReader["node_id"] as Guid?,
                npgsqlDataReader["job_id"] as Guid?,
                forMachine ? null : dataText,
                new DateTimeOffset((DateTime)npgsqlDataReader["created_at"]),
                forMachine || npgsqlDataReader["read_at"] is not DateTime readAt ? null : new DateTimeOffset(readAt),
                forMachine || npgsqlDataReader["resolved_at"] is not DateTime resolvedAt ? null : new DateTimeOffset(resolvedAt),
                DiGi.Node.Query.NodeEventText(nodeEventType, dataText, nodeEventActor),
                npgsqlDataReader["workflow_id"] as Guid?);
        }
    }
}
