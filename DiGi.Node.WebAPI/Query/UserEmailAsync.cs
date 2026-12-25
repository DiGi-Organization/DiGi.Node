using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves the caller of a route that accepts both credentials of a user: the session token (<see cref="SessionUserEmailAsync"/>) and, when the session does not resolve, a personal access token issued for <paramref name="scope"/>.
        /// <para>Only a route that calls this method accepts a token; the table of 04 §6.1 is the only list of those. Denies by default: a host without the user extension passes a null validator, and an unknown, revoked, expired or other-scope token resolves to null. A personal access token is not a session, so a password change is not checked for it here.</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="sessionValidityStore">The user extension's store of the time from which the sessions of an account are valid; null on a host without it.</param>
        /// <param name="accessTokenValidator">The user extension's personal access token validator; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="scope">The scope the route requires of a token, one of <see cref="DiGi.WebAPI.Constants.AccessTokenScope"/>.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The caller's email, or null on every denial path, and whether it came from a session; <c>IsUnavailable</c> is true only when a valid session token could not be judged, which the route answers with 503.</returns>
        public static async Task<(string? Email, bool IsSession, bool IsUnavailable)> UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator, string? authorizationHeader, string scope, CancellationToken cancellationToken = default)
        {
            (string? email, bool isUnavailable) = await SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, authorizationHeader, cancellationToken);
            if (email is not null || isUnavailable || accessTokenValidator is null)
            {
                return (email, email is not null, isUnavailable);
            }

            // A token that can start runs reads everything a token for reading does (04 §6.1).
            if (string.Equals(scope, DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, System.StringComparison.Ordinal))
            {
                return ((await accessTokenValidator.IdentityAsync(authorizationHeader, [DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, DiGi.WebAPI.Constants.AccessTokenScope.NodeRun], cancellationToken))?.Email, false, false);
            }

            return (await accessTokenValidator.EmailAsync(authorizationHeader, scope, cancellationToken), false, false);
        }
    }
}
