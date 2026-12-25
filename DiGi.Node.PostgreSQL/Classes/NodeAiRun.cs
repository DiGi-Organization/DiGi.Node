using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A run an AI model asks for, as the permissions need it (DiGi.Node documentation 19 §4). The server builds it from the
    /// credential and its own data, never from what the model says, except for the reason.
    /// </summary>
    public class NodeAiRun
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiRun"/> class.
        /// </summary>
        /// <param name="nodeJobCreator">Who asks: the AI Assistant or an access token.</param>
        /// <param name="accessTokenId">The identifier of the access token, or null for the AI Assistant.</param>
        /// <param name="tokenName">The name of the access token, or null.</param>
        /// <param name="reason">The model's own words on why, or null; cut to the longest kept.</param>
        /// <param name="nodePermissionAction">The action: a run on own or on shared machines.</param>
        /// <param name="packageManifests">The scripts the run would use.</param>
        /// <param name="nodeIds">The machines it could go to.</param>
        /// <param name="changesSharedData">Whether the run would write shared data when allowed to.</param>
        public NodeAiRun(
            NodeJobCreator nodeJobCreator,
            Guid? accessTokenId,
            string? tokenName,
            string? reason,
            NodePermissionAction nodePermissionAction,
            IEnumerable<PackageManifest>? packageManifests,
            IEnumerable<Guid>? nodeIds,
            bool changesSharedData = false)
        {
            CreatedBy = nodeJobCreator;
            AccessTokenId = accessTokenId;
            TokenName = tokenName;
            Reason = reason is { Length: > DiGi.Node.Constants.Limit.AiReasonLength } ? reason.Substring(0, DiGi.Node.Constants.Limit.AiReasonLength) : reason;
            Action = nodePermissionAction;
            Packages = packageManifests?.Where(x => x.Name is not null).Select(x => (x.Name!, x.Trust)).Distinct().ToList() ?? [];
            NodeIds = nodeIds?.Distinct().ToList() ?? [];
            ChangesSharedData = changesSharedData;
        }

        /// <summary>
        /// Gets who asks.
        /// </summary>
        public NodeJobCreator CreatedBy { get; }

        /// <summary>
        /// Gets the identifier of the access token, or null.
        /// </summary>
        public Guid? AccessTokenId { get; }

        /// <summary>
        /// Gets the name of the access token, or null.
        /// </summary>
        public string? TokenName { get; }

        /// <summary>
        /// Gets the model's own words on why, or null.
        /// </summary>
        public string? Reason { get; }

        /// <summary>
        /// Gets the action.
        /// </summary>
        public NodePermissionAction Action { get; }

        /// <summary>
        /// Gets the scripts the run would use, by name and trust level.
        /// </summary>
        public List<(string Name, PackageTrust Trust)> Packages { get; }

        /// <summary>
        /// Gets the machines the run could go to.
        /// </summary>
        public List<Guid> NodeIds { get; }

        /// <summary>
        /// Gets whether the run would write shared data when allowed to.
        /// </summary>
        public bool ChangesSharedData { get; }

        /// <summary>
        /// Gets the subject whose permissions apply.
        /// </summary>
        public NodePermissionSubject Subject => CreatedBy == NodeJobCreator.AccessToken ? NodePermissionSubject.AccessToken : NodePermissionSubject.Assistant;
    }
}
