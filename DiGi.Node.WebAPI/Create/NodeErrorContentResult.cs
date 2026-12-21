using DiGi.Node.Classes;
using DiGi.Node.WebAPI.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the failed answer of a route.
        /// </summary>
        /// <param name="statusCode">The HTTP status.</param>
        /// <param name="code">The stable error code, see <see cref="DiGi.Node.Constants.NodeErrorCode"/>.</param>
        /// <param name="message">A text for a person, or null.</param>
        /// <param name="retryAfterSeconds">The number of seconds of the <c>Retry-After</c> header, or null for no header.</param>
        /// <returns>The answer.</returns>
        public static NodeErrorContentResult NodeErrorContentResult(int statusCode, string? code, string? message = null, int? retryAfterSeconds = null)
        {
            return new NodeErrorContentResult
            {
                StatusCode = statusCode,
                ContentType = "application/json",
                Content = Core.Convert.ToSystem_String(new NodeErrorResult(code, message)),
                RetryAfterSeconds = retryAfterSeconds
            };
        }
    }
}
