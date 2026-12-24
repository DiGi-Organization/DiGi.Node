using DiGi.Core.Interfaces;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores one object that a step of the server made as an artifact of the account (18 §4), for a workflow that is running.
        /// <para>It goes the way of every upload: the quota of the account, the room on the disk, the check of the types and the commit are the same. The same object gives the same artifact, so a step that starts again after a restart stores nothing twice.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk.</param>
        /// <param name="nodeServerStepContext">The step that made the object, for the account and the workflow.</param>
        /// <param name="serializableObject">The object.</param>
        /// <param name="typeNames_Closure">The full names of the types that may stand inside the object.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id of the artifact, or null with the reason for the end of the workflow.</returns>
        /// <exception cref="InvalidOperationException">The artifact could not be stored although the account may store it: no folder or no room on the disk, too many unfinished uploads, or a content that breaks a rule of the artifacts.</exception>
        public static async Task<(string? Sha256, NodeJobReason Reason)> StoreNodeArtifactAsync(this NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeArtifactDisk nodeArtifactDisk, NodeServerStepContext nodeServerStepContext, ISerializableObject serializableObject, IEnumerable<string> typeNames_Closure, CancellationToken cancellationToken = default)
        {
            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeServerStepContext.UserId, cancellationToken: cancellationToken);
            NodeStorageState nodeStorageState = await nodePostgreSQLConverter.MeasureNodeStorageAsync(nodeServiceState, nodeArtifactDisk, nodeSettingResults, cancellationToken);
            if (nodeStorageState is not (NodeStorageState.Available or NodeStorageState.Limited) || Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory) is not string directory)
            {
                throw new InvalidOperationException($"The storage of the artifacts is {nodeStorageState}.");
            }

            byte[] content = Encoding.UTF8.GetBytes(Core.Convert.ToSystem_String(new List<ISerializableObject>() { serializableObject })!);
            NodeArtifactContentResult nodeArtifactContentResult = DiGi.Node.Query.NodeArtifactContentResult(new MemoryStream(content, false), NodeArtifactKind.Object, [serializableObject.GetType().FullName!], typeNames_Closure, cancellationToken: cancellationToken);
            if (nodeArtifactContentResult.Message is not null || nodeArtifactContentResult.Sha256 is not string sha256)
            {
                throw new InvalidOperationException($"The {serializableObject.GetType().Name} is no valid artifact: {nodeArtifactContentResult.Message}.");
            }

            using MemoryStream memoryStream = new();
            await using (GZipStream gZipStream = new(memoryStream, CompressionLevel.Optimal, true))
            {
                await gZipStream.WriteAsync(content, cancellationToken);
            }

            byte[] stored = memoryStream.ToArray();
            if (stored.Length > DiGi.Node.Constants.Limit.ArtifactStoredBytes)
            {
                return (null, NodeJobReason.OutputLimitExceeded);
            }

            Guid uploadId = Guid.NewGuid();
            long quotaBytes = (nodeSettingResults?.Find(x => x.Key == "artifacts.quotaGB")?.Value ?? 20) * DiGi.Node.Constants.Limit.GigabyteBytes;
            NodeArtifactOutcome nodeArtifactOutcome = await nodePostgreSQLConverter.InsertNodeArtifactUploadAsync(new NodeArtifactUpload(uploadId, nodeServerStepContext.UserId, null, null, null, null, null, NodeArtifactKind.Object, sha256, [], false), quotaBytes, cancellationToken: cancellationToken);
            if (nodeArtifactOutcome == NodeArtifactOutcome.QuotaExceeded)
            {
                return (null, NodeJobReason.QuotaExceeded);
            }

            if (nodeArtifactOutcome != NodeArtifactOutcome.Done)
            {
                throw new InvalidOperationException($"The upload of an artifact could not start: {nodeArtifactOutcome}.");
            }

            bool isCommitted = false;
            try
            {
                string directory_Upload = Query.ArtifactUploadDirectory(directory, uploadId);
                Directory.CreateDirectory(directory_Upload);
                string path_Upload = Path.Combine(directory_Upload, "1.gz");
                await File.WriteAllBytesAsync(path_Upload, stored, cancellationToken);

                string path = Query.ArtifactPath(directory, sha256)!;
                NodeArtifactCommitResult nodeArtifactCommitResult = await nodePostgreSQLConverter.CommitNodeArtifactUploadAsync(
                    uploadId,
                    nodeServerStepContext.UserId,
                    null,
                    nodeArtifactContentResult,
                    System.Convert.ToHexStringLower(SHA256.HashData(stored)),
                    stored.Length,
                    hasRow =>
                    {
                        if (hasRow && File.Exists(path))
                        {
                            return false;
                        }

                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        File.Move(path_Upload, path, true);
                        return true;
                    },
                    NodeArtifactRole.Intermediate,
                    nodeServerStepContext.WorkflowId,
                    null,
                    cancellationToken: cancellationToken);

                isCommitted = nodeArtifactCommitResult.NodeArtifact is not null;
                return isCommitted ? (sha256, NodeJobReason.Undefined) : throw new InvalidOperationException($"An artifact could not be committed: {nodeArtifactCommitResult.Outcome}.");
            }
            finally
            {
                if (!isCommitted)
                {
                    // Also after a stop, or the unfinished uploads of the account would fill its limit.
                    await nodePostgreSQLConverter.DeleteNodeArtifactUploadAsync(uploadId, cancellationToken: CancellationToken.None);
                }

                DeleteNodeArtifactUploadDirectory(directory, uploadId);
            }
        }
    }
}
