using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets every setting as it counts now, for an account or for everybody.
        /// <para>Without a stored value a setting has its default. Where the values of two levels break a pair of settings that depend on each other, the stricter value counts for both (24 §7 rule 3). A stored value outside its range is logged as an error.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account, or null for the values for everybody.</param>
        /// <param name="ahead">How far ahead to look, so that a change that still waits counts, or null for the values in effect now.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The settings, or null when the stored values could not be read; a caller then deletes nothing and adds nothing.</returns>
        public static async Task<List<NodeSettingResult>?> NodeSettingResultsAsync(this NpgsqlConnection? npgsqlConnection, int? userId, TimeSpan? ahead = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT key, source, value, previous_value, effective_at, now() + @ahead AS now
                FROM {Constants.TableName.Setting}
                WHERE user_id IS NULL OR user_id = @user_id;";

            Dictionary<(string Key, DiGi.Node.Enums.NodeSettingSource Source), long?> values = [];

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = (object?)userId ?? DBNull.Value });

                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ahead", NpgsqlDbType.Interval) { Value = ahead ?? TimeSpan.Zero });

                try
                {
                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        values[((string)npgsqlDataReader["key"], (DiGi.Node.Enums.NodeSettingSource)(short)npgsqlDataReader["source"])] = DiGi.Node.Query.NodeSettingValue(
                            npgsqlDataReader["value"] as long?,
                            npgsqlDataReader["previous_value"] as long?,
                            new DateTimeOffset((DateTime)npgsqlDataReader["effective_at"]),
                            new DateTimeOffset((DateTime)npgsqlDataReader["now"]));
                    }
                }
                catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
                {
                    return null;
                }
                catch (PostgresException postgresException)
                {
                    // Unreadable: the caller deletes nothing and opens nothing (24 §7).
                    Serilog.Modify.Log(postgresException, "{Method}: the settings could not be read", nameof(NodeSettingResultsAsync));
                    return null;
                }
            }

            List<NodeSettingResult> result = [];
            Dictionary<string, long> values_Effective = new(StringComparer.Ordinal);
            foreach (NodeSettingDefinition nodeSettingDefinition in DiGi.Node.Create.NodeSettingDefinitions())
            {
                string key = nodeSettingDefinition.Key!;

                NodeSettingResult nodeSettingResult = nodeSettingDefinition.NodeSettingResult(
                    values.TryGetValue((key, DiGi.Node.Enums.NodeSettingSource.Platform), out long? value_Platform) ? value_Platform : null,
                    values.TryGetValue((key, DiGi.Node.Enums.NodeSettingSource.Account), out long? value_Account) ? value_Account : null,
                    values.TryGetValue((key, DiGi.Node.Enums.NodeSettingSource.User), out long? value_User) ? value_User : null)!;

                if (nodeSettingResult.IsOutOfRange)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: a stored value of {Key} for account {UserId} is outside its range {Minimum} to {Maximum}", nameof(NodeSettingResultsAsync), key, userId?.ToString(CultureInfo.InvariantCulture) ?? "everybody", nodeSettingDefinition.Minimum.ToString(CultureInfo.InvariantCulture), nodeSettingDefinition.Maximum.ToString(CultureInfo.InvariantCulture));
                }

                result.Add(nodeSettingResult);
                values_Effective[key] = nodeSettingResult.Value;
            }

            while (DiGi.Node.Query.NodeSettingConflict(values_Effective) is List<string> keys)
            {
                long value = values_Effective[keys[1]];
                values_Effective[keys[0]] = value;

                int index = result.FindIndex(x => string.Equals(x.Key, keys[0], StringComparison.Ordinal));
                NodeSettingResult nodeSettingResult = result[index];
                result[index] = new NodeSettingResult(nodeSettingResult.Key, value, nodeSettingResult.Source, nodeSettingResult.Allowed, nodeSettingResult.PlatformValue, nodeSettingResult.AccountValue, nodeSettingResult.UserValue, nodeSettingResult.DefaultValue, nodeSettingResult.Minimum, nodeSettingResult.Maximum, nodeSettingResult.UserMinimum, nodeSettingResult.IsOutOfRange, nodeSettingResult.Description, nodeSettingResult.Unit, nodeSettingResult.NodeSettingSources);
            }

            return result;
        }
    }
}
