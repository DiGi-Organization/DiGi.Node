using DiGi.Core.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the single object an artifact of the server holds.
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="directory">The folder of the artifacts.</param>
        /// <param name="sha256">The artifact.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The object, or null when the artifact does not hold exactly one object of this type.</returns>
        /// <exception cref="IOException">Thrown when the file of the artifact cannot be read.</exception>
        public static async Task<T?> NodeArtifactObjectAsync<T>(string directory, string sha256, CancellationToken cancellationToken = default) where T : class, ISerializableObject
        {
            if (ArtifactPath(directory, sha256) is not string path)
            {
                return null;
            }

            await using FileStream fileStream = File.OpenRead(path);
            await using GZipStream gZipStream = new(fileStream, CompressionMode.Decompress);
            using StreamReader streamReader = new(gZipStream, Encoding.UTF8);
            string content = await streamReader.ReadToEndAsync(cancellationToken);

            List<ISerializableObject>? serializableObjects = Core.Convert.ToDiGi<ISerializableObject>(content);
            return serializableObjects is { Count: 1 } ? serializableObjects.First() as T : null;
        }
    }
}
