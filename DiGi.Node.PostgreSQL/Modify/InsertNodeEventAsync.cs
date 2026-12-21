using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Records one event for one account. It is called inside the transaction of the change it records.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeUser">The account that is told.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="data">The values of the message: names, counts and reasons, never a secret, an input or a result; or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the event was written.</returns>
        public static async Task<bool> InsertNodeEventAsync(this NpgsqlConnection? npgsqlConnection, NodeUser? nodeUser, NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity, NodeEventActor nodeEventActor, JsonObject? data, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeUser is null)
            {
                return false;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, data)
                VALUES (gen_random_uuid(), @user_id, @email, @type, @severity, @actor, @data);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = nodeUser.Email ?? string.Empty });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)nodeEventType });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)nodeEventSeverity });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)nodeEventActor });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("data", NpgsqlDbType.Jsonb) { Value = (object?)data?.ToJsonString() ?? DBNull.Value });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
