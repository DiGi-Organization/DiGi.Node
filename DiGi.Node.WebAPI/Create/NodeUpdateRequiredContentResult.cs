using DiGi.Node.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the 426 answer of a node below the minimum version (04 §7, D91): the tray shows "Update required" and keeps heartbeating, and the routes of the jobs it already holds stay open.
        /// </summary>
        /// <param name="minimumVersion">The lowest tray version that gets jobs.</param>
        /// <returns>The answer.</returns>
        public static ContentResult NodeUpdateRequiredContentResult(string? minimumVersion)
        {
            return new ContentResult
            {
                StatusCode = StatusCodes.Status426UpgradeRequired,
                ContentType = "application/json",
                Content = Core.Convert.ToSystem_String(new NodeUpdateRequiredResult(DiGi.Node.Constants.NodeErrorCode.UpdateRequired, "The tray must be updated before it takes new jobs.", minimumVersion)),
            };
        }
    }
}
