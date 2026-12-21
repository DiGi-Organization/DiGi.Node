using System.Security.Claims;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Validates a bearer token issued by the user extension and returns the account it carries. The logic is the one of DiGi.GIS.WebAPI's <c>GetUserEmail</c>, copied here because an extension must not reference another extension.
        /// <para>Denies by default, through <see cref="UserPrincipal"/> and one step further: a valid token that carries no usable identity cannot be attributed to a user, so it is a denial (a 401) rather than a write recorded under an empty account. A token that is not a user session - a <c>digi_node_</c> session of a machine or a <c>digi_job_</c> token - cannot validate here, so a node credential is refused on every <c>node/user/</c> route (04 §6).</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <returns>The <see cref="ClaimTypes.Email"/> the token carries, or null on every denial path.</returns>
        public static string? UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, string? authorizationHeader)
        {
            ClaimsPrincipal? principal = UserPrincipal(securityKeyManager, tokenRevocationStore, authorizationHeader);

            // Deny by default, fail closed: no principal, or one without an account of its own.
            string? email = principal?.FindFirst(ClaimTypes.Email)?.Value;
            return string.IsNullOrWhiteSpace(email) ? null : email;
        }
    }
}
