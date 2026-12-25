using DiGi.Node.Enums;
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
        /// Reads who created a job or a workflow of the account, and what a rule about cancelling it matches.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="id">The job or the workflow.</param>
        /// <param name="userId">The account.</param>
        /// <param name="isWorkflow">Whether it is a workflow.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The values, or null when the account has no such job or workflow.</returns>
        public static async Task<(NodeJobCreator CreatedBy, Guid? AccessTokenId, string? PackageName, PackageTrust PackageTrust, Guid? NodeId)?> NodeCancelSubjectAsync(this NpgsqlConnection npgsqlConnection, Guid id, int userId, bool isWorkflow, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            string commandText = isWorkflow
                ? $"SELECT created_by, access_token_id, NULL::text, 0::smallint, node_id FROM {Constants.TableName.Workflow} WHERE id = @id AND owner_user_id = @user_id;"
                : $"SELECT j.created_by, j.access_token_id, p.name, p.trust, COALESCE(j.claimed_node_id, j.node_id) FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id WHERE j.id = @id AND j.user_id = @user_id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            if (!await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return ((NodeJobCreator)npgsqlDataReader.GetInt16(0),
                npgsqlDataReader.IsDBNull(1) ? null : npgsqlDataReader.GetGuid(1),
                npgsqlDataReader.IsDBNull(2) ? null : npgsqlDataReader.GetString(2),
                (PackageTrust)npgsqlDataReader.GetInt16(3),
                npgsqlDataReader.IsDBNull(4) ? null : npgsqlDataReader.GetGuid(4));
        }
    }
}
