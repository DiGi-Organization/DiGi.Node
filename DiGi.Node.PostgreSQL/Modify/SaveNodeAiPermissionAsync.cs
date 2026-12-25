using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes the permissions of one AI subject, with no check of them.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction that holds the lock of the account.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodePermissionSubject">The kind of the subject.</param>
        /// <param name="accessTokenId">The access token, or null for the AI Assistant.</param>
        /// <param name="nodePermissionSettings">The permissions.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when written; false when they are over the largest size.</returns>
        public static async Task<bool> SaveNodeAiPermissionAsync(this NpgsqlConnection npgsqlConnection, NodeUser nodeUser, NodePermissionSubject nodePermissionSubject, Guid? accessTokenId, NodePermissionSettings nodePermissionSettings, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            string json = Core.Convert.ToSystem_String(nodePermissionSettings)!;
            if (System.Text.Encoding.UTF8.GetByteCount(json) > DiGi.Node.Constants.Limit.AiSettingsBytes)
            {
                return false;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.AiPermission} (id, user_id, email, subject, access_token_id, mode, settings)
                VALUES (gen_random_uuid(), @user_id, @email, @subject, @access_token_id, @mode, @settings)
                ON CONFLICT (user_id, subject, access_token_id) DO UPDATE SET email = excluded.email, mode = excluded.mode, settings = excluded.settings, updated_at = now();";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = nodeUser.Email });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("subject", NpgsqlDbType.Smallint) { Value = (short)nodePermissionSubject });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_token_id", NpgsqlDbType.Uuid) { Value = (object?)accessTokenId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("mode", NpgsqlDbType.Smallint) { Value = (short)nodePermissionSettings.Mode });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("settings", NpgsqlDbType.Jsonb) { Value = json });
            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);

            return true;
        }
    }
}
