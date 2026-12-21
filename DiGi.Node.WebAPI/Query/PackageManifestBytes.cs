using System;
using System.IO;
using System.IO.Compression;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the bytes of <c>manifest.json</c> as they lie in a package, which are what the release key signed (06 §2, D6). They are read, never written again from the object.
        /// <para>At most <see cref="Constants.Default.ManifestMaximumBytes"/> are read, so a package cannot make the route read an endless entry before its signature has been checked.</para>
        /// </summary>
        /// <param name="stream">The package as a readable and seekable stream, which is left open.</param>
        /// <returns>The bytes of the first entry named <c>manifest.json</c>, or null when there is none, it is larger than the limit, or the package cannot be read.</returns>
        public static byte[]? PackageManifestBytes(Stream? stream)
        {
            if (stream is null || !stream.CanRead || !stream.CanSeek)
            {
                return null;
            }

            try
            {
                stream.Position = 0;
                using ZipArchive zipArchive = new(stream, ZipArchiveMode.Read, leaveOpen: true);
                foreach (ZipArchiveEntry zipArchiveEntry in zipArchive.Entries)
                {
                    if (!string.Equals(zipArchiveEntry.FullName, DiGi.Node.Constants.FileName.Manifest, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    using Stream stream_Entry = zipArchiveEntry.Open();
                    using MemoryStream memoryStream = new();
                    byte[] buffer = new byte[81920];
                    int read;
                    while ((read = stream_Entry.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (memoryStream.Length + read > Constants.Default.ManifestMaximumBytes)
                        {
                            return null;
                        }

                        memoryStream.Write(buffer, 0, read);
                    }

                    return memoryStream.ToArray();
                }

                return null;
            }
            catch (Exception exception) when (exception is InvalidDataException or IOException or ArgumentException or NotSupportedException)
            {
                return null;
            }
        }
    }
}
