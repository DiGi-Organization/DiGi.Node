using DiGi.Core.Interfaces;
using DiGi.Node.Runtime.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// One artifact of an input: a file, or DiGi objects as JSON texts. Every reading makes new objects, as on a machine.
    /// </summary>
    public class NodeStepTestArtifact : INodeStepArtifact
    {
        private readonly List<string>? jsons;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestArtifact"/> class for objects.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="jsons">The JSON text of every object.</param>
        public NodeStepTestArtifact(string sha256, IEnumerable<string> jsons)
        {
            Sha256 = sha256;
            this.jsons = [.. jsons];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestArtifact"/> class for a file.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="path">The file.</param>
        /// <param name="fileName">The label of the file.</param>
        /// <param name="mediaType">The media type of the file.</param>
        public NodeStepTestArtifact(string sha256, string path, string? fileName, string? mediaType)
        {
            Sha256 = sha256;
            Path = path;
            FileName = fileName;
            MediaType = mediaType;
        }

        /// <inheritdoc/>
        public string? FileName { get; }

        /// <inheritdoc/>
        public string? MediaType { get; }

        /// <summary>
        /// Gets the file, or null for objects.
        /// </summary>
        public string? Path { get; }

        /// <inheritdoc/>
        public string Sha256 { get; }

        /// <inheritdoc/>
        public Task<IReadOnlyList<T>?> ObjectsAsync<T>(CancellationToken cancellationToken = default) where T : class
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (jsons is null)
            {
                return Task.FromResult<IReadOnlyList<T>?>(null);
            }

            List<T> result = [];
            foreach (string json in jsons)
            {
                if (Core.Convert.ToDiGi<ISerializableObject>(json)?.SingleOrDefault() is not T value)
                {
                    return Task.FromResult<IReadOnlyList<T>?>(null);
                }

                result.Add(value);
            }

            return Task.FromResult<IReadOnlyList<T>?>(result);
        }

        /// <inheritdoc/>
        public Task<Stream?> OpenAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<Stream?>(Path is null ? null : new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.Read));
        }
    }
}
