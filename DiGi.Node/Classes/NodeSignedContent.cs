using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A document signed with a release key: the release index (<see cref="NodeReleaseIndex"/>) or the list of server keys (<see cref="PackageKeyList"/>). The exact bytes travel beside the signature, so nothing has to be written again to check them.
    /// </summary>
    public class NodeSignedContent : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Content))]
        private readonly string? content;

        [JsonInclude, JsonPropertyName(nameof(Signature))]
        private readonly PackageSignature? signature;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSignedContent"/> class.
        /// </summary>
        /// <param name="content">The exact bytes of the document, Base64.</param>
        /// <param name="signature">The signature over the purpose of the document and its bytes, or null.</param>
        public NodeSignedContent(string? content, PackageSignature? signature)
            : base()
        {
            this.content = content;
            this.signature = Core.Query.Clone(signature);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSignedContent"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSignedContent">The instance to copy, or null for an empty instance.</param>
        public NodeSignedContent(NodeSignedContent? nodeSignedContent)
            : base(nodeSignedContent)
        {
            if (nodeSignedContent is not null)
            {
                content = nodeSignedContent.content;
                signature = Core.Query.Clone(nodeSignedContent.signature);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSignedContent"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSignedContent(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the exact bytes of the document, Base64.
        /// </summary>
        [JsonIgnore]
        public string? Content => content;

        /// <summary>
        /// Gets the signature over the purpose of the document and its bytes, or null.
        /// </summary>
        [JsonIgnore]
        public PackageSignature? Signature => Core.Query.Clone(signature);
    }
}
