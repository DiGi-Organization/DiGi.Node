using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Applies the pause switch and the choice "See" to a read by an AI model: the Assistant, or a token that can start runs
    /// (19 §2 and §3). Every other request passes, and the route judges its credential as before.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class NodeModelReadAttribute : Attribute, IAsyncActionFilter
    {
        /// <inheritdoc/>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            IServiceProvider serviceProvider = context.HttpContext.RequestServices;
            CancellationToken cancellationToken = context.HttpContext.RequestAborted;

            // The user's own read passes without a lookup of the account: the route does that itself.
            if (string.IsNullOrEmpty(context.HttpContext.Request.Headers[DiGi.Node.Constants.HeaderName.Subject]))
            {
                (string? email, bool isUnavailable) = await Query.SessionUserEmailAsync(
                    serviceProvider.GetService<DiGi.WebAPI.Classes.SecurityKeyManager>(),
                    serviceProvider.GetService<DiGi.WebAPI.Classes.TokenRevocationStore>(),
                    serviceProvider.GetService<DiGi.WebAPI.Classes.SessionValidityStore>(),
                    context.HttpContext.Request.Headers.Authorization,
                    cancellationToken);

                if (email is not null || isUnavailable)
                {
                    await next();
                    return;
                }
            }

            NodeRunCaller nodeRunCaller = await Query.NodeRunCallerAsync(
                serviceProvider.GetService<IUserDirectory>(),
                serviceProvider.GetService<DiGi.WebAPI.Classes.SecurityKeyManager>(),
                serviceProvider.GetService<DiGi.WebAPI.Classes.TokenRevocationStore>(),
                serviceProvider.GetService<DiGi.WebAPI.Classes.SessionValidityStore>(),
                serviceProvider.GetService<DiGi.WebAPI.Interfaces.IAccessTokenValidator>(),
                context.HttpContext.Request.Headers,
                cancellationToken);

            if (nodeRunCaller.CreatedBy is null)
            {
                context.Result = Query.NodeModelRefusal(context.HttpContext.Request.Headers);
                return;
            }

            if (nodeRunCaller.CreatedBy != NodeJobCreator.User && nodeRunCaller.NodeUserResult?.NodeUser is NodeUser nodeUser && serviceProvider.GetService<NodePostgreSQLConverter>() is NodePostgreSQLConverter nodePostgreSQLConverter)
            {
                Guid? accessTokenId = nodeRunCaller.AccessTokenIdentity?.Id;
                bool? isPaused = await nodePostgreSQLConverter.IsNodeAiPausedAsync(nodeUser.UserId, cancellationToken: cancellationToken);
                if (isPaused == true)
                {
                    context.Result = Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiPaused, "All AI models are paused for this account.");
                    return;
                }

                (NodePermissionSettings? nodePermissionSettings, _) = await nodePostgreSQLConverter.NodeAiPermissionAsync(nodeUser.UserId, accessTokenId is null ? NodePermissionSubject.Assistant : NodePermissionSubject.AccessToken, accessTokenId, cancellationToken: cancellationToken) ?? default;
                if (DiGi.Node.Query.NodePermissionResult(nodePermissionSettings, NodePermissionAction.Read).Permission != NodePermission.Allow)
                {
                    context.Result = Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiDenied, "The AI permissions of the account deny this.");
                    return;
                }
            }

            await next();
        }
    }
}
