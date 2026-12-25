using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Records one event for the owner of each workflow, with the name and version of its definition (17 §3.5). It is called inside the transaction of the change it records.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowIds">The workflows.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="data">Further values of the message: names, counts and reasons, never a secret, an input or a result; or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection.</returns>
        public static async Task<int> InsertNodeWorkflowEventAsync(
            this NpgsqlConnection? npgsqlConnection,
            IEnumerable<Guid>? workflowIds,
            NodeEventType nodeEventType,
            NodeEventSeverity nodeEventSeverity,
            NodeEventActor nodeEventActor,
            JsonObject? data = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            Guid[] ids = workflowIds?.ToArray() ?? [];
            if (ids.Length == 0)
            {
                return 0;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, workflow_id, data)
                SELECT gen_random_uuid(), w.owner_user_id, w.owner_email, @type, @severity, @actor, w.id,
                    jsonb_build_object('workflowName', w.definition ->> 'Name', 'workflowVersion', w.definition ->> 'Version', 'tokenName', w.permission ->> 'TokenName', 'allowedBy', w.permission ->> 'AllowedBy') || @data
                FROM {Constants.TableName.Workflow} w
                WHERE w.id = ANY (@ids);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = ids });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)nodeEventType });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)nodeEventSeverity });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)nodeEventActor });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("data", NpgsqlDbType.Jsonb) { Value = data?.ToJsonString() ?? "{}" });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
