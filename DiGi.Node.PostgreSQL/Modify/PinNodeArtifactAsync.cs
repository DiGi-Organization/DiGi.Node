using DiGi.Node.PostgreSQL.Classes;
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
        /// Keeps an artifact of an account until it is released, or releases it (18 §4.3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="userId">The account.</param>
        /// <param name="pinned">The answer whether it is kept.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the account has the artifact; false when it does not, or its time is over; null without a connection.</returns>
        public static async Task<bool?> PinNodeArtifactAsync(this NpgsqlConnection? npgsqlConnection, string? sha256, int userId, bool pinned, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (!DiGi.Node.Query.IsSha256(sha256))
            {
                return false;
            }

            string commandText = $"UPDATE {Constants.TableName.ArtifactReference} SET pinned = @pinned WHERE owner_user_id = @user_id AND sha256 = @sha256 AND (pinned OR expires_at IS NULL OR expires_at > now());";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("pinned", NpgsqlDbType.Boolean) { Value = pinned });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 0;
        }
    }
}
