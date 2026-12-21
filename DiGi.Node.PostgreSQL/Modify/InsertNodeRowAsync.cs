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
        /// Adds a machine row with the accepted owner row of the account that pairs it. It is called inside the transaction of the change it belongs to, with no limit check of its own.
        /// <para>The hardware reported at pairing becomes the machine's first specification (decision D5). An id or a public key that is already known adds nothing.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="node">The machine: its id, account, kind of key, name and first specification.</param>
        /// <param name="publicKey">The public part of its key, SPKI Base64.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when one machine row was added, false when the input is invalid or the id or the key is already known.</returns>
        public static async Task<bool> InsertNodeRowAsync(this NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.Node? node, string? publicKey, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            if (node is null || node.Id == Guid.Empty || node.UserId <= 0 || string.IsNullOrWhiteSpace(node.Email) || string.IsNullOrWhiteSpace(node.MachineName) || node.KeyKind == NodeKeyKind.Undefined || string.IsNullOrWhiteSpace(publicKey))
            {
                return false;
            }

            string commandText = $@"
                WITH inserted AS (
                    INSERT INTO {Constants.TableName.Node} (id, user_id, email, public_key, key_kind, key_created_at, machine_name, display_name, specification, specification_at)
                    VALUES (@id, @user_id, @email, @public_key, @key_kind, now(), @machine_name, @display_name, @specification, @specification_at)
                    ON CONFLICT DO NOTHING
                    RETURNING id)
                INSERT INTO {Constants.TableName.NodeAccess} (id, node_id, user_id, email, role, allow_write, accepted_at)
                SELECT gen_random_uuid(), id, @user_id, @email, 1, true, now() FROM inserted;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = node.Id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = node.UserId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = node.Email });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("public_key", NpgsqlDbType.Text) { Value = publicKey });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_kind", NpgsqlDbType.Smallint) { Value = (short)node.KeyKind });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("machine_name", NpgsqlDbType.Text) { Value = node.MachineName });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("display_name", NpgsqlDbType.Text) { Value = (object?)node.DisplayName ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("specification", NpgsqlDbType.Jsonb) { Value = (object?)Core.Convert.ToSystem_String(node.Specification) ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("specification_at", NpgsqlDbType.TimestampTz) { Value = node.SpecificationAt?.ToUniversalTime() ?? (object)DBNull.Value });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
