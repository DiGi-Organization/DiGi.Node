using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the permissions of one AI subject. A subject with none saved has the mode Ask me (19 §7).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="nodePermissionSubject">The kind of the subject.</param>
        /// <param name="accessTokenId">The identifier of the access token, or null for the AI Assistant.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The permissions, null when the stored ones cannot be read, and the moment they were saved, null for the default.</returns>
        public static async Task<(NodePermissionSettings? Settings, DateTimeOffset? UpdatedAt)> NodeAiPermissionAsync(this NpgsqlConnection npgsqlConnection, int userId, NodePermissionSubject nodePermissionSubject, Guid? accessTokenId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlCommand npgsqlCommand = new($"SELECT mode, settings::text, updated_at FROM {Constants.TableName.AiPermission} WHERE user_id = @user_id AND subject = @subject AND access_token_id IS NOT DISTINCT FROM @access_token_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("subject", NpgsqlDbType.Smallint) { Value = (short)nodePermissionSubject });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_token_id", NpgsqlDbType.Uuid) { Value = (object?)accessTokenId ?? DBNull.Value });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            if (!await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                return (DiGi.Node.Create.NodePermissionSettings(), null);
            }

            NodePermissionMode nodePermissionMode = (NodePermissionMode)npgsqlDataReader.GetInt16(0);
            DateTimeOffset updatedAt = new(npgsqlDataReader.GetDateTime(2));
            try
            {
                if (JsonNode.Parse(npgsqlDataReader.GetString(1)) is not JsonObject jsonObject)
                {
                    return (null, updatedAt);
                }

                // The column is the mode in force: a row whose two copies differ is not readable.
                NodePermissionSettings nodePermissionSettings = new(jsonObject);
                return (nodePermissionSettings.Mode == nodePermissionMode ? nodePermissionSettings : null, updatedAt);
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
            {
                Serilog.Modify.Log(exception, "{Method}: the permissions of the account {UserId} cannot be read", nameof(NodeAiPermissionAsync), userId);
                return (null, updatedAt);
            }
        }
    }
}
