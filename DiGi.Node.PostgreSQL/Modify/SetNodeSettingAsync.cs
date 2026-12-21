using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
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
        /// Sets or resets the value of a setting at one level, with the rules of 24 §7.
        /// <para>A value outside the range is refused; a user can only tighten a limit; a pair of settings that depend on each other stays in order. A change that shortens a retention period starts after <see cref="DiGi.Node.Constants.Duration.RetentionDelay"/> and can be taken back until then. The change is logged, and the accounts it concerns are told.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="key">The key of the setting.</param>
        /// <param name="nodeSettingSource">The level: everybody, one account set by the operator, or the own value of a user.</param>
        /// <param name="nodeUser">The account of an account or user value; null for everybody.</param>
        /// <param name="value">The value, or null to reset the level.</param>
        /// <param name="reason">The reason, required for a change of the operator.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change.</returns>
        public static async Task<NodeSettingChangeResult> SetNodeSettingAsync(this NpgsqlConnection? npgsqlConnection, string? key, NodeSettingSource nodeSettingSource, NodeUser? nodeUser, long? value, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.Undefined);
            }

            NodeSettingDefinition? nodeSettingDefinition = DiGi.Node.Create.NodeSettingDefinitions().FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
            if (nodeSettingDefinition is null || nodeSettingDefinition.NodeSettingSources?.Contains(nodeSettingSource) != true)
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.NotAllowed);
            }

            bool isPlatform = nodeSettingSource == NodeSettingSource.Platform;
            if (isPlatform != (nodeUser is null) || (nodeSettingSource != NodeSettingSource.User && string.IsNullOrWhiteSpace(reason)))
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.Invalid);
            }

            long minimum = nodeSettingSource == NodeSettingSource.User ? nodeSettingDefinition.UserMinimum ?? nodeSettingDefinition.Minimum : nodeSettingDefinition.Minimum;
            if (value < minimum || value > nodeSettingDefinition.Maximum)
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.OutOfRange);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser?.UserId ?? 0 });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(nodeUser?.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            NodeSettingResult? nodeSettingResult = nodeSettingResults?.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
            if (nodeSettingResults is null || nodeSettingResult is null)
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.Unavailable);
            }

            long? value_Previous = nodeSettingSource switch
            {
                NodeSettingSource.Platform => nodeSettingResult.PlatformValue,
                NodeSettingSource.Account => nodeSettingResult.AccountValue,
                _ => nodeSettingResult.UserValue,
            };

            NodeSettingResult nodeSettingResult_Changed = nodeSettingDefinition.NodeSettingResult(
                nodeSettingSource == NodeSettingSource.Platform ? value : nodeSettingResult.PlatformValue,
                nodeSettingSource == NodeSettingSource.Account ? value : nodeSettingResult.AccountValue,
                nodeSettingSource == NodeSettingSource.User ? value : nodeSettingResult.UserValue)!;

            // A user can only tighten what the operator allows, unless the setting is a free choice.
            if (nodeSettingSource == NodeSettingSource.User && !nodeSettingDefinition.IsFreeChoice && value > nodeSettingResult_Changed.Allowed)
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.NotAllowed);
            }

            // A shortening that still waits counts here, so both sides of a pair can be shortened at once; a read keeps the pair in order until both apply.
            List<NodeSettingResult>? nodeSettingResults_Pending = await npgsqlConnection.NodeSettingResultsAsync(nodeUser?.UserId, DiGi.Node.Constants.Duration.RetentionDelay, commandTimeout, cancellationToken);
            if (nodeSettingResults_Pending is null)
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.Unavailable);
            }

            Dictionary<string, long> values = nodeSettingResults_Pending.ToDictionary(x => x.Key!, x => x.Value, StringComparer.Ordinal);
            values[key!] = nodeSettingResult_Changed.Value;
            if (DiGi.Node.Query.NodeSettingConflict(values) is List<string> keys && keys.Contains(key!))
            {
                return new NodeSettingChangeResult(NodeSettingChangeOutcome.Conflict, keys);
            }

            bool isDelayed = key!.StartsWith("retention.", StringComparison.Ordinal) && nodeSettingResult_Changed.Value < nodeSettingResult.Value;
            object userId = (object?)nodeUser?.UserId ?? DBNull.Value;
            DateTimeOffset? effectiveAt = null;

            string commandText = value is null && !isDelayed
                ? $@"DELETE FROM {Constants.TableName.Setting} WHERE key = @key AND source = @source AND user_id IS NOT DISTINCT FROM @user_id RETURNING now();"
                : $@"
                    INSERT INTO {Constants.TableName.Setting} (key, source, user_id, value, previous_value, effective_at, reason, updated_at)
                    VALUES (@key, @source, @user_id, @value, @previous_value, now() + @delay, @reason, now())
                    ON CONFLICT (key, source, user_id) DO UPDATE SET value = @value, previous_value = @previous_value, effective_at = now() + @delay, reason = @reason, updated_at = now()
                    RETURNING effective_at;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("key", NpgsqlDbType.Text) { Value = key });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("source", NpgsqlDbType.Smallint) { Value = (short)nodeSettingSource });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("value", NpgsqlDbType.Bigint) { Value = (object?)value ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("previous_value", NpgsqlDbType.Bigint) { Value = (object?)value_Previous ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("delay", NpgsqlDbType.Interval) { Value = isDelayed ? DiGi.Node.Constants.Duration.RetentionDelay : TimeSpan.Zero });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = (object?)reason ?? DBNull.Value });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is DateTime dateTime && isDelayed)
                {
                    effectiveAt = new DateTimeOffset(dateTime);
                }
            }

            JsonObject data = new()
            {
                ["key"] = key,
                ["oldValue"] = nodeSettingResult.Value,
                ["newValue"] = nodeSettingResult_Changed.Value,
                ["effectiveAt"] = effectiveAt?.ToString("O", CultureInfo.InvariantCulture),
            };

            // The account is told of a change of its own values (24 §7 rule 5): the operator's value for it, and the user's own.
            if (nodeSettingSource != NodeSettingSource.Platform && nodeSettingResult_Changed.Value != nodeSettingResult.Value && !isDelayed)
            {
                await npgsqlConnection.InsertNodeEventAsync(nodeUser, NodeEventType.SettingChanged, NodeEventSeverity.Notice, nodeSettingSource == NodeSettingSource.User ? NodeEventActor.User : NodeEventActor.System, data, commandTimeout, cancellationToken);
            }
            else if (isDelayed && nodeSettingSource != NodeSettingSource.Platform)
            {
                await npgsqlConnection.InsertNodeEventAsync(nodeUser, NodeEventType.RetentionShortened, NodeEventSeverity.Notice, nodeSettingSource == NodeSettingSource.User ? NodeEventActor.User : NodeEventActor.System, data, commandTimeout, cancellationToken);
            }
            else if (isDelayed && isPlatform)
            {
                string commandText_Event = $@"
                    INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, data)
                    SELECT gen_random_uuid(), user_id, max(email), @type, @severity, @actor, @data
                    FROM {Constants.TableName.Job}
                    GROUP BY user_id;";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Event, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)NodeEventType.RetentionShortened });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Notice });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)NodeEventActor.System });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("data", NpgsqlDbType.Jsonb) { Value = data.ToJsonString() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            Serilog.Modify.Log("{Method}: setting {Key} of {Source} for account {UserId} changed from {PreviousValue} to {Value}; reason {Reason}", nameof(SetNodeSettingAsync), key, nodeSettingSource, nodeUser?.UserId.ToString(CultureInfo.InvariantCulture) ?? "everybody", value_Previous?.ToString(CultureInfo.InvariantCulture) ?? "none", value?.ToString(CultureInfo.InvariantCulture) ?? "none", reason ?? "none");

            return new NodeSettingChangeResult(isDelayed ? NodeSettingChangeOutcome.Delayed : NodeSettingChangeOutcome.Stored, null, effectiveAt);
        }
    }
}
