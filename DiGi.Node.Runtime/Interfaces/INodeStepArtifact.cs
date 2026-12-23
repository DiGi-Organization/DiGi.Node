using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Interfaces
{
    /// <summary>
    /// Defines the handle of one artifact of an input.
    /// <para>Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.</para>
    /// </summary>
    public interface INodeStepArtifact
    {
        /// <summary>
        /// Gets the id of the artifact as lower-case hexadecimal.
        /// </summary>
        string Sha256 { get; }

        /// <summary>
        /// Gets the file name of an artifact that is a file, or null. It is a label and never a path.
        /// </summary>
        string? FileName { get; }

        /// <summary>
        /// Gets the media type of an artifact that is a file, or null.
        /// </summary>
        string? MediaType { get; }

        /// <summary>
        /// Opens the uncompressed content of a file. The caller disposes the stream.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>The stream, or null for an artifact of objects: those are read only through <see cref="ObjectsAsync"/>, which checks their types.</returns>
        Task<Stream?> OpenAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Reads the objects of the artifact. Every type in it is checked against the manifest and the files of the package before any object is made.
        /// </summary>
        /// <typeparam name="T">The type of the objects, one the manifest allows for the input.</typeparam>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>The objects in their order, or null when the artifact is a file or holds an object of another type.</returns>
        Task<IReadOnlyList<T>?> ObjectsAsync<T>(CancellationToken cancellationToken = default) where T : class;
    }
}
