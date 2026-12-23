using System;
using System.IO;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the folder that holds the parts of an unfinished upload.
        /// </summary>
        /// <param name="directory">The folder of the artifacts.</param>
        /// <param name="uploadId">The upload, or null for the folder of all uploads.</param>
        /// <returns>The path.</returns>
        public static string ArtifactUploadDirectory(string directory, Guid? uploadId = null)
        {
            string result = Path.Combine(directory, Constants.DirectoryName.Uploads);
            return uploadId is Guid guid ? Path.Combine(result, guid.ToString("N")) : result;
        }
    }
}
