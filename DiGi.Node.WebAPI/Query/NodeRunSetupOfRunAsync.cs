using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The saved setup a run request names, as it stands now: it must be the caller's and run the script of the request.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="setupId">The setup the request names.</param>
        /// <param name="packageName">The script of the request, or null for a workflow.</param>
        /// <param name="packageTrust">Whose script that is.</param>
        /// <param name="workflowName">The workflow of the request, or null for a script.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeAdminConfiguration">The keys of the system definitions.</param>
        /// <param name="packageManifests_ServerStep">The steps the server itself runs.</param>
        /// <param name="userDirectory">The accounts of the platform.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The setup, or the refusal: 404 for a setup that is not the caller's, 400 for another script, 503 when the data cannot be read.</returns>
        public static async Task<(NodeRunSetupResult? NodeRunSetupResult, IActionResult? Refusal)> NodeRunSetupOfRunAsync(
            this NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeUser nodeUser,
            Guid setupId,
            string? packageName,
            PackageTrust packageTrust,
            string? workflowName,
            NodeServiceState nodeServiceState,
            NodeAdminConfiguration nodeAdminConfiguration,
            IEnumerable<PackageManifest> packageManifests_ServerStep,
            IUserDirectory? userDirectory,
            CancellationToken cancellationToken = default)
        {
            NodeErrorContentResult nodeErrorContentResult_Unavailable = Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);

            List<NodeRunSetupResult>? nodeRunSetupResults = await nodePostgreSQLConverter.NodeRunSetupResultsAsync(nodeUser.UserId, setupId, cancellationToken: cancellationToken);
            if (nodeRunSetupResults is null || userDirectory is null)
            {
                return (null, nodeErrorContentResult_Unavailable);
            }

            if (nodeRunSetupResults.FirstOrDefault()?.NodeRunSetup is not NodeRunSetup nodeRunSetup)
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such setup."));
            }

            if (nodeRunSetup.PackageName != packageName || nodeRunSetup.WorkflowName != workflowName || (packageName is not null && nodeRunSetup.Trust != packageTrust))
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The saved setup runs a different script."));
            }

            List<NodeRunSetupResult>? nodeRunSetupResults_State = await nodePostgreSQLConverter.NodeRunSetupStatesAsync(nodeUser, nodeRunSetupResults, nodeServiceState, nodeAdminConfiguration, packageManifests_ServerStep, userDirectory, cancellationToken);

            return nodeRunSetupResults_State?.FirstOrDefault() is NodeRunSetupResult nodeRunSetupResult
                ? (nodeRunSetupResult, null)
                : (null, nodeErrorContentResult_Unavailable);
        }
    }
}
