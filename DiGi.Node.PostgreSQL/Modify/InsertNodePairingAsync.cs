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
        /// Adds a pairing request: the codes, the reported machine with its hardware, and its public key. No event is recorded here; the approval tells the account.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodePairing">The pairing request: codes, machine, hardware, public key and expiry.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the row was added, false when the input is invalid or the device code is already known, or null without a connection or when the tables are missing.</returns>
        public static async Task<bool?> InsertNodePairingAsync(this NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodePairing? nodePairing, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (nodePairing is null || string.IsNullOrWhiteSpace(nodePairing.DeviceCodeHash) || string.IsNullOrWhiteSpace(nodePairing.UserCode) || string.IsNullOrWhiteSpace(nodePairing.PublicKey) || nodePairing.KeyKind == NodeKeyKind.Undefined || nodePairing.ExpiresAt is null)
            {
                return false;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.Pairing} (device_code_hash, user_code, machine_name, os_version, app_version, hardware, request_ip_country, public_key, key_kind, expires_at)
                VALUES (@device_code_hash, @user_code, @machine_name, @os_version, @app_version, @hardware, @request_ip_country, @public_key, @key_kind, @expires_at)
                ON CONFLICT DO NOTHING;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("device_code_hash", NpgsqlDbType.Text) { Value = nodePairing.DeviceCodeHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_code", NpgsqlDbType.Text) { Value = nodePairing.UserCode });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("machine_name", NpgsqlDbType.Text) { Value = nodePairing.MachineName ?? string.Empty });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("os_version", NpgsqlDbType.Text) { Value = (object?)nodePairing.OsVersion ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("app_version", NpgsqlDbType.Text) { Value = (object?)nodePairing.AppVersion ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("hardware", NpgsqlDbType.Jsonb) { Value = (object?)Core.Convert.ToSystem_String(nodePairing.Hardware) ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("request_ip_country", NpgsqlDbType.Text) { Value = (object?)nodePairing.RequestIpCountry ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("public_key", NpgsqlDbType.Text) { Value = nodePairing.PublicKey });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_kind", NpgsqlDbType.Smallint) { Value = (short)nodePairing.KeyKind });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("expires_at", NpgsqlDbType.TimestampTz) { Value = nodePairing.ExpiresAt?.ToUniversalTime() ?? (object)DBNull.Value });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
