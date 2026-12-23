using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves the caller of a route that takes the user session alone: validates a bearer token issued by the user extension and returns the account it carries. A personal access token is not a session and resolves to no account. The token checks are the ones of DiGi.GIS.WebAPI's <c>GetUserEmail</c>, copied here because an extension must not reference another extension.
        /// <para>Denies by default, through <see cref="UserPrincipalAsync"/>: a valid token that carries no usable identity cannot be attributed to a user, so it is a denial (a 401) rather than a write recorded under an empty account. A token that is not a user session - a <c>digi_node_</c> session of a machine or a <c>digi_job_</c> token - cannot validate here, so a node credential is refused on every <c>node/user/</c> route (04 §6).</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="sessionValidityStore">The user extension's store of the time from which the sessions of an account are valid; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The <see cref="ClaimTypes.Email"/> the token carries, or null on every denial path; <c>IsUnavailable</c> is true only when a valid token could not be judged, which the route answers with 503.</returns>
        public static async Task<(string? Email, bool IsUnavailable)> SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, string? authorizationHeader, CancellationToken cancellationToken = default)
        {
            (ClaimsPrincipal? principal, bool isUnavailable) = await UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, authorizationHeader, cancellationToken);

            // Deny by default, fail closed: no principal, or one without an account of its own.
            string? email = principal?.FindFirst(ClaimTypes.Email)?.Value;
            return (string.IsNullOrWhiteSpace(email) ? null : email, isUnavailable);
        }
    }
}
