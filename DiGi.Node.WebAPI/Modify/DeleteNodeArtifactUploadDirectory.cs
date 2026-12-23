using System;
using System.IO;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes the folder of an upload with everything in it. What cannot be deleted now is left to the sweep.
        /// </summary>
        /// <param name="directory">The folder of the artifacts.</param>
        /// <param name="uploadId">The upload.</param>
        /// <returns>True when the folder is gone.</returns>
        public static bool DeleteNodeArtifactUploadDirectory(string directory, Guid uploadId)
        {
            string directory_Upload = Query.ArtifactUploadDirectory(directory, uploadId);
            try
            {
                if (Directory.Exists(directory_Upload))
                {
                    Directory.Delete(directory_Upload, true);
                }

                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Method}: the folder of upload {UploadId} was not deleted", nameof(DeleteNodeArtifactUploadDirectory), uploadId);
                return false;
            }
        }
    }
}
