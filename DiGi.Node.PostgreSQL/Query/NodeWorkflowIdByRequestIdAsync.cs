using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Looks for the workflow an earlier request with the same id made.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="requestId">The id of the request.</param>
        /// <param name="name">The name of the workflow asked for.</param>
        /// <param name="version">The version of the workflow asked for.</param>
        /// <param name="parametersJson">The values of the parameters.</param>
        /// <param name="nodeJobTarget">Which machines may run its jobs.</param>
        /// <param name="nodeId">The machine, when the target is one machine.</param>
        /// <param name="isTrial">True when a trial run was asked for.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Repeated with the workflow when the request asked for the same; Conflict when it asked for something else; or null when there was none.</returns>
        public static async Task<NodeWorkflowInsertResult?> NodeWorkflowIdByRequestIdAsync(
            this NpgsqlConnection? npgsqlConnection,
            int userId,
            Guid requestId,
            string? name,
            string? version,
            string? parametersJson,
            DiGi.Node.Enums.NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            bool isTrial = false,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT id, definition ->> 'Name' = @name AND definition ->> 'Version' = @version AND parameters = @parameters AND target = @target AND node_id IS NOT DISTINCT FROM @node_id AND trial = @trial
                FROM {Constants.TableName.Workflow}
                WHERE owner_user_id = @user_id AND request_id = @request_id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("request_id", NpgsqlDbType.Uuid) { Value = requestId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = name ?? string.Empty });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("version", NpgsqlDbType.Text) { Value = version ?? string.Empty });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("parameters", NpgsqlDbType.Jsonb) { Value = parametersJson ?? "{}" });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeJobTarget });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("trial", NpgsqlDbType.Boolean) { Value = isTrial });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

            return await npgsqlDataReader.ReadAsync(cancellationToken) ? new NodeWorkflowInsertResult(npgsqlDataReader.GetBoolean(1) ? NodeInsertOutcome.Repeated : NodeInsertOutcome.Conflict, npgsqlDataReader.GetGuid(0)) : null;
        }
    }
}
