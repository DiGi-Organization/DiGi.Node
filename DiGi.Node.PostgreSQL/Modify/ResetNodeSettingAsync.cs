using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Removes the value of a setting at one level, so the next level or the default counts. A reset that shortens a retention period waits like any other change that does.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="key">The key of the setting.</param>
        /// <param name="nodeSettingSource">The level: everybody, one account set by the operator, or the own value of a user.</param>
        /// <param name="nodeUser">The account of an account or user value; null for everybody.</param>
        /// <param name="reason">The reason, required for a change of the operator.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change.</returns>
        public static Task<NodeSettingChangeResult> ResetNodeSettingAsync(this NpgsqlConnection? npgsqlConnection, string? key, NodeSettingSource nodeSettingSource, NodeUser? nodeUser, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            return npgsqlConnection.SetNodeSettingAsync(key, nodeSettingSource, nodeUser, null, reason, commandTimeout, cancellationToken);
        }
    }
}
