using System;
using System.IO;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Measures the disk of the artifact folder (18 §4.6). A host may register its own, for example for a folder on a network drive.
    /// </summary>
    public class NodeArtifactDisk
    {
        /// <summary>
        /// Gets the free space and the size of the disk a folder lies on.
        /// </summary>
        /// <param name="directory">The full path of the folder, which need not exist yet.</param>
        /// <returns>Both in bytes, or null when they cannot be read; nothing is stored then.</returns>
        public virtual (long FreeBytes, long TotalBytes)? Space(string directory)
        {
            try
            {
                DriveInfo driveInfo = new(Path.GetPathRoot(directory)!);
                return (driveInfo.AvailableFreeSpace, driveInfo.TotalSize);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Serilog.Modify.Log(exception, "{Type}: the disk of the artifacts could not be measured", nameof(NodeArtifactDisk));
                return null;
            }
        }
    }
}
