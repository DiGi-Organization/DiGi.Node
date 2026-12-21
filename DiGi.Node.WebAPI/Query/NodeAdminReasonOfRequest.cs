using DiGi.Node.Classes;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the reason of an operator action from its body, a <see cref="NodeReasonRequest"/>, checked as <see cref="NodeAdminReason(string?)"/> does.
        /// </summary>
        /// <param name="jsonObject">The body as it arrived.</param>
        /// <returns>The trimmed reason, or null when the body does not hold a usable one: a member of another kind, a missing, blank or too long reason, or a reason with a control character.</returns>
        public static string? NodeAdminReasonOfRequest(JsonObject? jsonObject)
        {
            JsonObject? jsonObject_Request = RequestJsonObject(jsonObject, typeof(NodeReasonRequest));
            return jsonObject_Request is null ? null : NodeAdminReason(new NodeReasonRequest(jsonObject_Request).Reason);
        }
    }
}
