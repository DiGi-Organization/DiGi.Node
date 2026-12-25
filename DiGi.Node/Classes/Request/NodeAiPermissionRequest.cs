using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The new permissions of one AI subject.
    /// </summary>
    public class NodeAiPermissionRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Subject))]
        private readonly NodePermissionSubject subject;

        [JsonInclude, JsonPropertyName(nameof(AccessTokenId))]
        private readonly Guid? accessTokenId;

        [JsonInclude, JsonPropertyName(nameof(Settings))]
        private readonly NodePermissionSettings? settings;

        [JsonInclude, JsonPropertyName(nameof(CancelJobs))]
        private readonly bool cancelJobs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPermissionRequest"/> class.
        /// </summary>
        /// <param name="subject">The kind of the subject.</param>
        /// <param name="accessTokenId">The identifier of the access token, or null for the AI Assistant.</param>
        /// <param name="settings">The permissions.</param>
        /// <param name="cancelJobs">Whether to cancel the queued and running jobs of the subject.</param>
        public NodeAiPermissionRequest(NodePermissionSubject subject, Guid? accessTokenId, NodePermissionSettings? settings, bool cancelJobs)
            : base()
        {
            this.subject = subject;
            this.accessTokenId = accessTokenId;
            this.settings = settings is null ? null : new NodePermissionSettings(settings);
            this.cancelJobs = cancelJobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPermissionRequest"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeAiPermissionRequest">The instance to copy.</param>
        public NodeAiPermissionRequest(NodeAiPermissionRequest? nodeAiPermissionRequest)
            : base(nodeAiPermissionRequest)
        {
            if (nodeAiPermissionRequest is not null)
            {
                subject = nodeAiPermissionRequest.subject;
                accessTokenId = nodeAiPermissionRequest.accessTokenId;
                settings = nodeAiPermissionRequest.settings is null ? null : new NodePermissionSettings(nodeAiPermissionRequest.settings);
                cancelJobs = nodeAiPermissionRequest.cancelJobs;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPermissionRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAiPermissionRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the kind of the subject.
        /// </summary>
        [JsonIgnore]
        public NodePermissionSubject Subject => subject;

        /// <summary>
        /// Gets the identifier of the access token, or null for the AI Assistant.
        /// </summary>
        [JsonIgnore]
        public Guid? AccessTokenId => accessTokenId;

        /// <summary>
        /// Gets the permissions.
        /// </summary>
        [JsonIgnore]
        public NodePermissionSettings? Settings => settings is null ? null : new NodePermissionSettings(settings);

        /// <summary>
        /// Gets whether to cancel the queued and running jobs of the subject.
        /// </summary>
        [JsonIgnore]
        public bool CancelJobs => cancelJobs;
    }
}
