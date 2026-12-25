using DiGi.Node.Classes;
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
        /// Removes the rules about a machine that is removed: a rule goes with its machine and never falls back to a wider one
        /// (19 §4).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside the transaction that removes the machine.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task that ends when done.</returns>
        public static async Task DeleteNodeAiRulesAsync(this NpgsqlConnection npgsqlConnection, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            List<(Guid Id, string Settings)> rows = [];
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT id, settings::text FROM {Constants.TableName.AiPermission} WHERE settings::text LIKE @pattern FOR UPDATE;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("pattern", NpgsqlDbType.Text) { Value = $"%{nodeId}%" });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    rows.Add((npgsqlDataReader.GetGuid(0), npgsqlDataReader.GetString(1)));
                }
            }

            foreach ((Guid id, string settings) in rows)
            {
                if (JsonNode.Parse(settings) is not JsonObject jsonObject)
                {
                    continue;
                }

                NodePermissionSettings nodePermissionSettings = new(jsonObject);
                NodePermissionSettings nodePermissionSettings_New = new(nodePermissionSettings.Mode, nodePermissionSettings.Choices, nodePermissionSettings.Rules?.Where(x => x.NodeId != nodeId), nodePermissionSettings.Limits);

                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.AiPermission} SET settings = @settings WHERE id = @id;", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("settings", NpgsqlDbType.Jsonb) { Value = Core.Convert.ToSystem_String(nodePermissionSettings_New) });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
        }
    }
}
