using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One AI subject of an account with its permissions.
    /// </summary>
    public class NodeAiSubject : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Subject))]
        private readonly NodePermissionSubject subject;

        [JsonInclude, JsonPropertyName(nameof(AccessTokenId))]
        private readonly Guid? accessTokenId;

        [JsonInclude, JsonPropertyName(nameof(TokenName))]
        private readonly string? tokenName;

        [JsonInclude, JsonPropertyName(nameof(Settings))]
        private readonly NodePermissionSettings? settings;

        [JsonInclude, JsonPropertyName(nameof(UpdatedAt))]
        private readonly DateTimeOffset? updatedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiSubject"/> class.
        /// </summary>
        /// <param name="subject">The kind of the subject.</param>
        /// <param name="accessTokenId">The identifier of the access token, or null for the AI Assistant.</param>
        /// <param name="tokenName">The name of the access token, or null.</param>
        /// <param name="settings">The permissions in force, or null when the stored ones cannot be read.</param>
        /// <param name="updatedAt">The moment the permissions were last saved, or null when they are the default.</param>
        public NodeAiSubject(NodePermissionSubject subject, Guid? accessTokenId, string? tokenName, NodePermissionSettings? settings, DateTimeOffset? updatedAt)
            : base()
        {
            this.subject = subject;
            this.accessTokenId = accessTokenId;
            this.tokenName = tokenName;
            this.settings = settings is null ? null : new NodePermissionSettings(settings);
            this.updatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiSubject"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeAiSubject">The instance to copy.</param>
        public NodeAiSubject(NodeAiSubject? nodeAiSubject)
            : base(nodeAiSubject)
        {
            if (nodeAiSubject is not null)
            {
                subject = nodeAiSubject.subject;
                accessTokenId = nodeAiSubject.accessTokenId;
                tokenName = nodeAiSubject.tokenName;
                settings = nodeAiSubject.settings is null ? null : new NodePermissionSettings(nodeAiSubject.settings);
                updatedAt = nodeAiSubject.updatedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiSubject"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAiSubject(JsonObject? jsonObject)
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
        /// Gets the name of the access token, or null.
        /// </summary>
        [JsonIgnore]
        public string? TokenName => tokenName;

        /// <summary>
        /// Gets the permissions in force, or null when the stored ones cannot be read.
        /// </summary>
        [JsonIgnore]
        public NodePermissionSettings? Settings => settings is null ? null : new NodePermissionSettings(settings);

        /// <summary>
        /// Gets the moment the permissions were last saved, or null when they are the default.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? UpdatedAt => updatedAt;
    }
}
