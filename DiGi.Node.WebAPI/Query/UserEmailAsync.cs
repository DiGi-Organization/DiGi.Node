using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves the caller of a route that accepts both credentials of a user: the session token (<see cref="UserEmail"/>) and, when the session does not resolve, a personal access token issued for <paramref name="scope"/>.
        /// <para>Only a route that calls this method accepts a token; the table of 04 §6.1 is the only list of those. Denies by default: a host without the user extension passes a null validator, and an unknown, revoked, expired or other-scope token resolves to null.</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="accessTokenValidator">The user extension's personal access token validator; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="scope">The scope the route requires of a token, one of <see cref="DiGi.WebAPI.Constants.AccessTokenScope"/>.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The caller's email, or null on every denial path.</returns>
        public static async Task<string?> UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator, string? authorizationHeader, string scope, CancellationToken cancellationToken = default)
        {
            string? email = UserEmail(securityKeyManager, tokenRevocationStore, authorizationHeader);
            if (email is not null || accessTokenValidator is null)
            {
                return email;
            }

            return await accessTokenValidator.EmailAsync(authorizationHeader, scope, cancellationToken);
        }
    }
}
