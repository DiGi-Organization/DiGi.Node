using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves the caller of a route that starts or cancels a run: the user's session, or a personal access token of the scope
        /// <c>node.run</c> (04 §6.1). A token is its own subject; a session is the AI Assistant when it carries the subject header.
        /// </summary>
        /// <param name="userDirectory">The user directory; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The user extension's security key manager.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store.</param>
        /// <param name="sessionValidityStore">The user extension's store of the time from which sessions are valid.</param>
        /// <param name="accessTokenValidator">The personal access tokens.</param>
        /// <param name="headerDictionary">The headers of the request.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The caller.</returns>
        public static async Task<NodeRunCaller> NodeRunCallerAsync(IUserDirectory? userDirectory, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator, IHeaderDictionary headerDictionary, CancellationToken cancellationToken = default)
        {
            string? subject = headerDictionary[DiGi.Node.Constants.HeaderName.Subject];
            NodeJobCreator? nodeJobCreator = string.IsNullOrEmpty(subject) ? NodeJobCreator.User
                : string.Equals(subject, DiGi.Node.Constants.HeaderName.SubjectAssistant, StringComparison.Ordinal) ? NodeJobCreator.Assistant : null;

            if (userDirectory is null)
            {
                return new NodeRunCaller(null, nodeJobCreator, null);
            }

            string? authorizationHeader = headerDictionary.Authorization;
            (string? email, bool isUnavailable) = await SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, authorizationHeader, cancellationToken);
            if (isUnavailable)
            {
                return new NodeRunCaller(null, nodeJobCreator, null);
            }

            DiGi.WebAPI.Classes.AccessTokenIdentity? accessTokenIdentity = null;
            if (email is null && accessTokenValidator is not null)
            {
                accessTokenIdentity = await accessTokenValidator.IdentityAsync(authorizationHeader, [DiGi.WebAPI.Constants.AccessTokenScope.NodeRun], cancellationToken);
                if (accessTokenIdentity is not null)
                {
                    email = accessTokenIdentity.Email;

                    // A token is a model whatever the header says; an unknown value is still refused.
                    nodeJobCreator = nodeJobCreator is null ? null : NodeJobCreator.AccessToken;
                }
            }

            NodeUserResult? nodeUserResult = email is null ? new NodeUserResult((NodeUser?)null) : await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);

            return new NodeRunCaller(nodeUserResult, nodeJobCreator, accessTokenIdentity);
        }
    }
}
