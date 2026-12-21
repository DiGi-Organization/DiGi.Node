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
        /// Validates a bearer token issued by the user extension and returns the identity it carries. The logic is the one of DiGi.GIS.WebAPI's <c>GetUserEmail</c>, copied here because an extension must not reference another extension.
        /// <para>Denies by default: a missing <see cref="DiGi.WebAPI.Classes.SecurityKeyManager"/> or <see cref="DiGi.WebAPI.Classes.TokenRevocationStore"/> (a host without the user extension), a missing or malformed <c>Authorization</c> header, a failed signature or lifetime check, or a revoked <c>jti</c> all answer <c>null</c>. Callers map <c>null</c> to HTTP 401.</para>
        /// <para>A token that is not a user session - a <c>digi_node_</c> session of a machine or a <c>digi_job_</c> token - cannot validate here, so a node credential is refused on every <c>node/user/</c> route (04 §6).</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <returns>The <see cref="ClaimTypes.Email"/> the token carries, or null on every denial path.</returns>
        public static string? UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, string? authorizationHeader)
        {
            if (securityKeyManager is null || tokenRevocationStore is null)
            {
                return null;
            }

            string? BearerToken(string? header)
            {
                const string prefix = "Bearer ";
                if (string.IsNullOrWhiteSpace(header) || !header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                return header[prefix.Length..].Trim();
            }

            string? token = BearerToken(authorizationHeader);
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
            if (!string.IsNullOrWhiteSpace(jti) && tokenRevocationStore.IsRevoked(jti))
            {
                return null;
            }

            string? email = principal.FindFirst(ClaimTypes.Email)?.Value;

            // A valid token that carries no usable identity cannot be attributed to a user, so it is a denial
            // (a 401) rather than a write recorded under an empty account - deny by default, fail closed.
            return string.IsNullOrWhiteSpace(email) ? null : email;
        }
    }
}
