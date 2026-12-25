using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Says why an AI model may not cancel a job or a workflow (19 §2 and §5). A choice of Ask answers 403 <c>AskUser</c> with
        /// no waiting state; a token's user is told once. The Assistant's own card calls the route again without the header.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The node database.</param>
        /// <param name="nodeRunCaller">The caller, a model.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="id">The job or the workflow.</param>
        /// <param name="isWorkflow">Whether it is a workflow.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The refusal, or null when the model may cancel or there is nothing of the account to cancel.</returns>
        public static async Task<NodeErrorContentResult?> NodeAiCancelRefusalAsync(NodePostgreSQLConverter nodePostgreSQLConverter, NodeRunCaller nodeRunCaller, NodeUser nodeUser, Guid id, bool isWorkflow, CancellationToken cancellationToken = default)
        {
            if (await nodePostgreSQLConverter.IsNodeAiPausedAsync(nodeUser.UserId, cancellationToken: cancellationToken) is not bool isPaused)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (isPaused)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiPaused, "All AI models are paused for this account.");
            }

            if (await nodePostgreSQLConverter.NodeCancelSubjectAsync(id, nodeUser.UserId, isWorkflow, cancellationToken: cancellationToken) is not { } value)
            {
                return null;
            }

            Guid? accessTokenId = nodeRunCaller.AccessTokenIdentity?.Id;
            NodePermissionSubject nodePermissionSubject = accessTokenId is null ? NodePermissionSubject.Assistant : NodePermissionSubject.AccessToken;
            (NodePermissionSettings? nodePermissionSettings, _) = await nodePostgreSQLConverter.NodeAiPermissionAsync(nodeUser.UserId, nodePermissionSubject, accessTokenId, cancellationToken: cancellationToken) ?? default;

            NodePermissionAction nodePermissionAction = value.CreatedBy == nodeRunCaller.CreatedBy && value.AccessTokenId == accessTokenId ? NodePermissionAction.CancelOwnJob : NodePermissionAction.CancelOtherJob;
            NodePermission nodePermission = DiGi.Node.Query.NodePermissionResult(nodePermissionSettings, nodePermissionAction, value.PackageName, value.PackageTrust, value.NodeId is Guid nodeId ? [nodeId] : null).Permission;
            switch (nodePermission)
            {
                case NodePermission.Allow:
                    return null;

                case NodePermission.Ask:
                    if (accessTokenId is not null)
                    {
                        await nodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(isWorkflow ? null : id, isWorkflow ? id : null, nodeRunCaller.AccessTokenIdentity!.Name, cancellationToken: cancellationToken);
                    }

                    return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AskUser, "The user has to cancel this.");

                default:
                    return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiDenied, "The AI permissions of the account deny this.");
            }
        }
    }
}
