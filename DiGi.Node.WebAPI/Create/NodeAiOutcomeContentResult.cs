using DiGi.Node.PostgreSQL.Enums;
using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Gives the answer of a route for a change of the AI permissions, or an answer to a waiting request, that was not done.
        /// </summary>
        /// <param name="nodeAiOutcome">What happened.</param>
        /// <param name="message">Why it is invalid or not found, or null.</param>
        /// <returns>The error, or null when it was done or already so.</returns>
        public static NodeErrorContentResult? NodeAiOutcomeContentResult(NodeAiOutcome nodeAiOutcome, string? message = null)
        {
            switch (nodeAiOutcome)
            {
                case NodeAiOutcome.Done:
                case NodeAiOutcome.Repeated:
                    return null;

                case NodeAiOutcome.Conflict:
                    return NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, message ?? "The request no longer waits for an answer.");

                case NodeAiOutcome.NotFound:
                    return NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, message ?? "There is no such request.");

                case NodeAiOutcome.Invalid:
                    return NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message ?? "That cannot be allowed without asking, or there are too many rules.");

                case NodeAiOutcome.AiPaused:
                    return NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiPaused, "All AI models are paused for this account.");

                case NodeAiOutcome.AiDenied:
                    return NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiDenied, "The AI permissions of the account deny this.");

                case NodeAiOutcome.LimitReached:
                    return NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many jobs or workflows are running.", Constants.Default.RetryAfterSeconds);

                case NodeAiOutcome.SessionNotFresh:
                    return NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.SessionNotFresh, "Sign in with your password again to allow more.");

                default:
                    return NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }
        }
    }
}
