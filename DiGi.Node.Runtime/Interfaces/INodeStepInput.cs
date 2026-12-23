using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Interfaces
{
    /// <summary>
    /// Defines one named input of a step: its artifacts in the order the server gave them.
    /// <para>Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.</para>
    /// </summary>
    public interface INodeStepInput
    {
        /// <summary>
        /// Gets the artifacts.
        /// </summary>
        IReadOnlyList<INodeStepArtifact> Artifacts { get; }

        /// <summary>
        /// Gets the number of elements there should be. For a step that collects the outputs of a map it is higher than <see cref="ActualCount"/> when elements failed within the limit of the workflow.
        /// </summary>
        int ExpectedCount { get; }

        /// <summary>
        /// Gets the number of elements there are.
        /// </summary>
        int ActualCount { get; }

        /// <summary>
        /// Reads the only object of an input that takes one.
        /// </summary>
        /// <typeparam name="T">The type of the object, one the manifest allows for the input.</typeparam>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>The object, or null when the input does not hold exactly one or it is of another type.</returns>
        Task<T?> SingleAsync<T>(CancellationToken cancellationToken = default) where T : class;

        /// <summary>
        /// Puts the only file of an input that takes one on this machine, under a name the worker chooses.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>The path of the file, or null when the input does not hold exactly one file.</returns>
        Task<string?> SingleFileAsync(CancellationToken cancellationToken = default);
    }
}
