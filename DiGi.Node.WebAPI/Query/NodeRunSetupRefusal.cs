using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Whether a run of a saved setup may start (25 §6). Unless the user saw what differs and starts it anyway, nothing may differ, and the request must be the setup as it is.
        /// </summary>
        /// <param name="nodeRunSetupResult">The setup as it stands now.</param>
        /// <param name="version">The version the request runs.</param>
        /// <param name="parametersJson">The parameters of the request.</param>
        /// <param name="nodeJobTarget">The machine selection of the request.</param>
        /// <param name="nodeId">The machine of the request.</param>
        /// <param name="isConfirmed">True when the user's own session said the differences were seen.</param>
        /// <returns>Null when the run may start; 409 with the differences; 400 for a request that is not the setup.</returns>
        public static IActionResult? NodeRunSetupRefusal(this NodeRunSetupResult? nodeRunSetupResult, string? version, string? parametersJson, NodeJobTarget nodeJobTarget, Guid? nodeId, bool isConfirmed)
        {
            if (isConfirmed || nodeRunSetupResult?.NodeRunSetup is not NodeRunSetup nodeRunSetup)
            {
                return null;
            }

            if (nodeRunSetupResult.Differences is { Count: > 0 } differences)
            {
                return new ContentResult()
                {
                    Content = Core.Convert.ToSystem_String(new NodeRunSetupDiffersResult(DiGi.Node.Constants.NodeErrorCode.SetupDiffers, "The setup differs from the last time, so nothing was started.", differences))!,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status409Conflict,
                };
            }

            bool isSameParameters;
            try
            {
                isSameParameters = JsonNode.DeepEquals(JsonNode.Parse(nodeRunSetup.ParametersJson ?? "{}"), JsonNode.Parse(parametersJson ?? "{}"));
            }
            catch (Exception exception) when (exception is JsonException or ArgumentException)
            {
                isSameParameters = false;
            }

            if (version != nodeRunSetupResult.Version || !isSameParameters || nodeJobTarget != nodeRunSetup.Target || nodeId != nodeRunSetup.NodeId)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The request is not the saved setup: its newest version, parameters and machine selection.");
            }

            return null;
        }
    }
}
