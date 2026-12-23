using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Validates a bearer token issued by the user extension and returns the identity it carries, without asking it for an account.
        /// <para>Denies by default: a missing <see cref="DiGi.WebAPI.Classes.SecurityKeyManager"/>, <see cref="DiGi.WebAPI.Classes.TokenRevocationStore"/> or <see cref="DiGi.WebAPI.Classes.SessionValidityStore"/> (a host without the user extension), a missing or malformed <c>Authorization</c> header, a failed signature or lifetime check, a revoked <c>jti</c>, a token without an account or a time, and a session a password change ended all answer no principal. A session is ended when its user signed in with the password (<c>auth_time</c>; <c>iat</c> for a token without it) before <c>users.sessions_valid_from</c>, compared in whole seconds, so refreshing an ended session does not bring it back. Callers map that to HTTP 401. A failed read of <c>sessions_valid_from</c> also answers no principal, but says so apart: the caller answers 503, because the web pages sign the user out on a 401 (DiGi-Organization/DiGi.Node#33).</para>
        /// <para>The principal is where <see cref="DiGi.WebAPI.Query.IsSessionFresh(System.Security.Claims.ClaimsPrincipal?, int, DateTimeOffset?)"/> reads the sign-in time: these controllers take no <c>[Authorize]</c> and the host never fills <c>ControllerBase.User</c>, so the freshness of a session is read from the token this method validated.</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="sessionValidityStore">The user extension's store of the time from which the sessions of an account are valid; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The identity of the token, or null on every denial path; <c>IsUnavailable</c> is true only when a valid token could not be judged because <c>sessions_valid_from</c> was not read.</returns>
        public static async Task<(ClaimsPrincipal? ClaimsPrincipal, bool IsUnavailable)> UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, string? authorizationHeader, CancellationToken cancellationToken = default)
        {
            if (securityKeyManager is null || tokenRevocationStore is null || sessionValidityStore is null)
            {
                return (null, false);
            }

            const string prefix = "Bearer ";
            if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return (null, false);
            }

            string? token = authorizationHeader[prefix.Length..].Trim();
            if (string.IsNullOrWhiteSpace(token))
            {
                return (null, false);
            }

            TokenValidationParameters parameters = new()
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = false,
                ValidateAudience = false,
                IssuerSigningKeyResolver = (_, _, _, _) =>
                {
                    List<SecurityKey> symmetricSecurityKeys = [];
                    foreach (DiGi.WebAPI.Classes.SecurityKey securityKey in securityKeyManager.SecurityKeys)
                    {
                        symmetricSecurityKeys.Add(new SymmetricSecurityKey(securityKey.GetBytes()));
                    }

                    return symmetricSecurityKeys;
                }
            };

            ClaimsPrincipal? principal;
            try
            {
                principal = new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _);
            }
            catch (Exception)
            {
                // A failed signature, an expired token or an unreadable manager all deny; every one of them is a 401.
                return (null, false);
            }

            if (principal is null)
            {
                return (null, false);
            }

            string? jti = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            if (!string.IsNullOrWhiteSpace(jti) && tokenRevocationStore.IsRevoked(jti))
            {
                return (null, false);
            }

            // The sign-in time first: session/refresh writes a new iat and copies auth_time.
            DateTimeOffset? dateTimeOffset = DiGi.WebAPI.Query.AuthenticatedAt(principal) ?? DiGi.WebAPI.Query.IssuedAt(principal);
            DiGi.WebAPI.Enums.SessionValidity sessionValidity = await sessionValidityStore.SessionValidityAsync(principal.FindFirst(ClaimTypes.Email)?.Value, dateTimeOffset, cancellationToken);

            // Only Valid passes; Ended and Undefined are the same denial.
            return sessionValidity == DiGi.WebAPI.Enums.SessionValidity.Valid ? (principal, false) : (null, sessionValidity == DiGi.WebAPI.Enums.SessionValidity.Unavailable);
        }
    }
}
