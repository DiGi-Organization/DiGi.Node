using DiGi.Node.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// An upload of an artifact: what was promised and which parts are there.
    /// </summary>
    public class NodeArtifactUpload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactUpload"/> class.
        /// </summary>
        /// <param name="id">The id of the upload.</param>
        /// <param name="userId">The account it counts for.</param>
        /// <param name="jobId">The job whose output it is, or null for an upload of a user.</param>
        /// <param name="claimId">The claim that made the output, or null.</param>
        /// <param name="outputName">The declared output, or null.</param>
        /// <param name="mediaType">The media type of a file, or null.</param>
        /// <param name="fileName">The name of the file, or null.</param>
        /// <param name="kind">What the artifact holds.</param>
        /// <param name="sha256">The promised id of the artifact.</param>
        /// <param name="parts">The received parts in the order of their numbers.</param>
        /// <param name="isCommitted">The answer whether it was committed; its parts are gone then.</param>
        public NodeArtifactUpload(
            Guid id,
            int userId,
            Guid? jobId,
            Guid? claimId,
            string? outputName,
            string? mediaType,
            string? fileName,
            NodeArtifactKind kind,
            string sha256,
            List<NodeArtifactPart> parts,
            bool isCommitted)
        {
            Id = id;
            UserId = userId;
            JobId = jobId;
            ClaimId = claimId;
            OutputName = outputName;
            MediaType = mediaType;
            FileName = fileName;
            Kind = kind;
            Sha256 = sha256;
            Parts = parts;
            IsCommitted = isCommitted;
        }

        /// <summary>
        /// Gets the id of the upload.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the account it counts for.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets the job whose output it is, or null for an upload of a user.
        /// </summary>
        public Guid? JobId { get; }

        /// <summary>
        /// Gets the claim that made the output, or null.
        /// </summary>
        public Guid? ClaimId { get; }

        /// <summary>
        /// Gets the declared output, or null.
        /// </summary>
        public string? OutputName { get; }

        /// <summary>
        /// Gets the media type of a file, or null.
        /// </summary>
        public string? MediaType { get; }

        /// <summary>
        /// Gets the name of the file, or null.
        /// </summary>
        public string? FileName { get; }

        /// <summary>
        /// Gets what the artifact holds.
        /// </summary>
        public NodeArtifactKind Kind { get; }

        /// <summary>
        /// Gets the promised id of the artifact.
        /// </summary>
        public string Sha256 { get; }

        /// <summary>
        /// Gets the received parts in the order of their numbers.
        /// </summary>
        public List<NodeArtifactPart> Parts { get; }

        /// <summary>
        /// Gets the answer whether it was committed; its parts are gone then.
        /// </summary>
        public bool IsCommitted { get; }
    }
}
