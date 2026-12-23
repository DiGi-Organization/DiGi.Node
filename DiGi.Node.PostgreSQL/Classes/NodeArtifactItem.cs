using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What a workflow must know of an artifact its account may use, without opening the file.
    /// </summary>
    public class NodeArtifactItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactItem"/> class.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="nodeArtifactKind">The kind.</param>
        /// <param name="typeNames">The types of its elements, or null for a file.</param>
        /// <param name="elementCount">The number of its elements, or null for a file.</param>
        /// <param name="mediaType">The media type of a file, or null.</param>
        /// <param name="fileName">The file name the account gave it, or null.</param>
        public NodeArtifactItem(string sha256, NodeArtifactKind nodeArtifactKind, IReadOnlyList<string>? typeNames, int? elementCount, string? mediaType, string? fileName)
        {
            Sha256 = sha256;
            Kind = nodeArtifactKind;
            TypeNames = typeNames;
            ElementCount = nodeArtifactKind == NodeArtifactKind.File ? 1 : elementCount ?? 0;
            MediaType = mediaType;
            FileName = fileName;
        }

        /// <summary>
        /// Gets the id of the artifact.
        /// </summary>
        public string Sha256 { get; }

        /// <summary>
        /// Gets the kind.
        /// </summary>
        public NodeArtifactKind Kind { get; }

        /// <summary>
        /// Gets the types of its elements, or null for a file.
        /// </summary>
        public IReadOnlyList<string>? TypeNames { get; }

        /// <summary>
        /// Gets the number of its elements. A file is one element.
        /// </summary>
        public int ElementCount { get; }

        /// <summary>
        /// Gets the media type of a file, or null.
        /// </summary>
        public string? MediaType { get; }

        /// <summary>
        /// Gets the file name the account gave it, or null.
        /// </summary>
        public string? FileName { get; }
    }
}
