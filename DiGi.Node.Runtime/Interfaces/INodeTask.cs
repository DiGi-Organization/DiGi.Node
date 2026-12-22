using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Interfaces
{
    /// <summary>
    /// Defines the entry point of a task package. The worker creates one instance through its public constructor without parameters and calls it once.
    /// <para>Packages compile against this interface, so a released version never changes.</para>
    /// </summary>
    public interface INodeTask
    {
        /// <summary>
        /// Runs the job. An exception means that the job failed; a <see cref="System.OperationCanceledException"/> after <see cref="INodeJobContext.CancellationToken"/> was cancelled means that it stopped as asked.
        /// </summary>
        /// <param name="nodeJobContext">What the job sees of the node that runs it.</param>
        /// <returns>The result as JSON text, at most 1 MiB, or null for a job without one.</returns>
        Task<string?> ExecuteAsync(INodeJobContext nodeJobContext);
    }
}
