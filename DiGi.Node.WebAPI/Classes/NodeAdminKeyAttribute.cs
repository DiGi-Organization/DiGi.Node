using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Refuses a request to an operator route without a valid <c>key</c> header before its body is read (<c>Coding - WebAPI Simple Authorization.md</c>).
    /// <para>The check inside each action comes only after the body was read and parsed, up to about 70 MB for a package. It stays there, so a controller without this attribute still refuses.</para>
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class NodeAdminKeyAttribute : Attribute, IAuthorizationFilter
    {
        /// <summary>
        /// Answers 401 when the key of the request does not open the operator routes. The key that was sent is never logged.
        /// </summary>
        /// <param name="context">The request, before its body is bound.</param>
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (context.HttpContext.RequestServices.GetService<NodeAdminConfiguration>().IsAuthorized(context.HttpContext.Request.Headers["key"]))
            {
                return;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request to {Route} without a valid operator key was refused.", nameof(NodeAdminKeyAttribute), context.ActionDescriptor.AttributeRouteInfo?.Template ?? string.Empty);
            context.Result = Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
        }
    }
}
