using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores the notification preferences of an account for the categories given (17 §6); the categories not given keep what they had.
        /// <para>The channels that cannot be muted are stored on whatever was asked (Security always reaches the bell, the tray and e-mail). A channel stored earlier that this version has no name for stays in its category (D63): a client that does not know it cannot send it, and must not lose it. An undefined category or channel is not stored.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="nodeNotificationPreferences">The preferences to store, one per category; the last one of a category counts.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when they were stored or there was nothing to store; false without a connection.</returns>
        public static async Task<bool> SetNodeNotificationPreferencesAsync(this NpgsqlConnection? npgsqlConnection, int userId, IEnumerable<NodeNotificationPreference>? nodeNotificationPreferences, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            Dictionary<NodeEventCategory, List<NodeNotificationChannel>> dictionary = [];
            foreach (NodeNotificationPreference nodeNotificationPreference in nodeNotificationPreferences ?? [])
            {
                if (nodeNotificationPreference is not null && nodeNotificationPreference.Category != NodeEventCategory.Undefined)
                {
                    dictionary[nodeNotificationPreference.Category] = nodeNotificationPreference.Channels ?? [];
                }
            }

            if (dictionary.Count == 0)
            {
                return true;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // The row is locked while the unknown channels of the categories given are read, so two writes cannot lose each other's.
            string commandText_Insert = $"INSERT INTO {Constants.TableName.NotificationPreference} (user_id, preferences) VALUES (@user_id, '{{}}'::jsonb) ON CONFLICT (user_id) DO NOTHING;";
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Insert, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            string? json_Stored;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT preferences::text FROM {Constants.TableName.NotificationPreference} WHERE user_id = @user_id FOR UPDATE;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                json_Stored = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as string;
            }

            Dictionary<NodeEventCategory, List<NodeNotificationChannel>> dictionary_Stored = [];
            foreach (NodeNotificationPreference nodeNotificationPreference in Create.NodeNotificationPreferencesFromJson(json_Stored))
            {
                dictionary_Stored[nodeNotificationPreference.Category] = nodeNotificationPreference.Channels ?? [];
            }

            JsonObject jsonObject = [];
            foreach (KeyValuePair<NodeEventCategory, List<NodeNotificationChannel>> keyValuePair in dictionary)
            {
                IEnumerable<NodeNotificationChannel> nodeNotificationChannels_Unknown = dictionary_Stored.TryGetValue(keyValuePair.Key, out List<NodeNotificationChannel>? nodeNotificationChannels_Stored) ? nodeNotificationChannels_Stored.Where(x => !Enum.IsDefined(x)) : [];

                JsonArray jsonArray = [];
                foreach (NodeNotificationChannel nodeNotificationChannel in keyValuePair.Value.Where(x => x != NodeNotificationChannel.Undefined).Concat(DiGi.Node.Query.NodeNotificationChannels(keyValuePair.Key)).Concat(nodeNotificationChannels_Unknown).Distinct().OrderBy(x => (int)x))
                {
                    jsonArray.Add((int)nodeNotificationChannel);
                }

                jsonObject[((int)keyValuePair.Key).ToString(CultureInfo.InvariantCulture)] = jsonArray;
            }

            // jsonb || replaces the categories that are given and keeps the others.
            string commandText = $"UPDATE {Constants.TableName.NotificationPreference} SET preferences = preferences || @preferences, updated_at = now() WHERE user_id = @user_id;";
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("preferences", NpgsqlDbType.Jsonb) { Value = jsonObject.ToJsonString() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
