using System;
using System.Threading;
using System.Threading.Tasks;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Authenticates one request of a machine: the bearer token of a session it opened by signing a challenge, prefixed <see cref="DiGi.Node.Constants.TokenPrefix.Session"/>.
        /// <para>Denies by default: a missing or foreign token, an expired session, a revoked machine, a key that is no longer one of the machine's keys (its rotation lapsed or was replaced), or an unreadable database all answer null, which the caller maps to 401. A user session or a job token is refused here, so a <c>node/user/</c> route is never reached with a machine's credential and the other way round (04 §6).</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="commandTimeout">The timeout of a database command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine and the key that signed the session, or null on every denial path.</returns>
        public static async Task<NodeSessionIdentity?> NodeSessionIdentityAsync(this NodePostgreSQLConverter? nodePostgreSQLConverter, string? authorizationHeader, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (nodePostgreSQLConverter is null)
            {
                return null;
            }

            const string prefix = "Bearer ";
            if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string? sessionToken = authorizationHeader[prefix.Length..].Trim();
            if (string.IsNullOrWhiteSpace(sessionToken) || !sessionToken.StartsWith(DiGi.Node.Constants.TokenPrefix.Session, StringComparison.Ordinal))
            {
                return null;
            }

            NodeSessionLookupResult? nodeSessionLookupResult = await nodePostgreSQLConverter.NodeSessionAsync(Query.SessionTokenHash(sessionToken)!, commandTimeout, cancellationToken);
            if (nodeSessionLookupResult?.Node is null || nodeSessionLookupResult.KeyPublicHash is null)
            {
                return null;
            }

            DiGi.Node.PostgreSQL.Classes.NodeKeyResult? nodeKeyResult = await nodePostgreSQLConverter.NodeKeyAsync(nodeSessionLookupResult.Node.Id, commandTimeout, cancellationToken);
            if (nodeKeyResult is null)
            {
                return null;
            }

            // The session is usable only while the key that signed it is one of the machine's keys: the current one,
            // or the pending one of a rotation that has not lapsed (04 §2.5, D2).
            string? hash_Current = DiGi.Node.Query.KeyPublicHash(nodeKeyResult.PublicKey);
            string? hash_Pending = DiGi.Node.Query.KeyPublicHash(nodeKeyResult.PendingPublicKey);
            if (nodeSessionLookupResult.KeyPublicHash != hash_Current && nodeSessionLookupResult.KeyPublicHash != hash_Pending)
            {
                return null;
            }

            return new NodeSessionIdentity(nodeSessionLookupResult.Node, nodeSessionLookupResult.KeyPublicHash, nodeSessionLookupResult.KeyPublicHash == hash_Pending);
        }
    }
}
