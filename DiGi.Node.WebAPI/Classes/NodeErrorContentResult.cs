using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The failed answer of a route: the JSON of a <see cref="DiGi.Node.Classes.NodeErrorResult"/>, and a <c>Retry-After</c> header when the caller should try again later.
    /// </summary>
    public class NodeErrorContentResult : ContentResult
    {
        /// <summary>
        /// Gets or sets the number of seconds of the <c>Retry-After</c> header, or null for no header.
        /// </summary>
        public int? RetryAfterSeconds { get; set; }

        /// <inheritdoc/>
        public override Task ExecuteResultAsync(ActionContext context)
        {
            if (context is not null && RetryAfterSeconds is int retryAfterSeconds)
            {
                context.HttpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString(CultureInfo.InvariantCulture);
            }

            return base.ExecuteResultAsync(context!);
        }
    }
}
