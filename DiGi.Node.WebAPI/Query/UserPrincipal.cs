using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Validates a bearer token issued by the user extension and returns the identity it carries, without asking it for an account.
        /// <para>Denies by default: a missing <see cref="DiGi.WebAPI.Classes.SecurityKeyManager"/> or <see cref="DiGi.WebAPI.Classes.TokenRevocationStore"/> (a host without the user extension), a missing or malformed <c>Authorization</c> header, a failed signature or lifetime check, or a revoked <c>jti</c> all answer null. Callers map null to HTTP 401. The principal is where <see cref="DiGi.WebAPI.Query.IsSessionFresh(System.Security.Claims.ClaimsPrincipal?, int, DateTimeOffset?)"/> reads the sign-in time: these controllers take no <c>[Authorize]</c> and the host never fills <c>ControllerBase.User</c>, so the freshness of a session is read from the token this method validated.</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <returns>The identity of the token, or null on every denial path.</returns>
        public static ClaimsPrincipal? UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, string? authorizationHeader)
        {
            if (securityKeyManager is null || tokenRevocationStore is null)
            {
                return null;
            }

            const string prefix = "Bearer ";
            if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string? token = authorizationHeader[prefix.Length..].Trim();
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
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
                return null;
            }

            if (principal is null)
            {
                return null;
            }

            string? jti = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            return !string.IsNullOrWhiteSpace(jti) && tokenRevocationStore.IsRevoked(jti) ? null : principal;
        }
    }
}
