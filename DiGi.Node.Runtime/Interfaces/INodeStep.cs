using DiGi.Node.Runtime.Classes;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Interfaces
{
    /// <summary>
    /// Defines the entry point of a step package: a pure function from its inputs and parameters to its outputs. The worker creates one instance through its public constructor without parameters and calls it once.
    /// <para>Packages compile against this interface, so a released version never changes.</para>
    /// </summary>
    public interface INodeStep
    {
        /// <summary>
        /// Runs the step. An exception means that the step failed; a <see cref="System.OperationCanceledException"/> after <see cref="INodeStepContext.CancellationToken"/> was cancelled means that it stopped as asked.
        /// </summary>
        /// <param name="nodeStepContext">What the step sees of the node that runs it.</param>
        /// <returns>The result. When it says succeeded, the outputs added must match the manifest of the package, or the job fails.</returns>
        Task<NodeStepResult> ExecuteAsync(INodeStepContext nodeStepContext);
    }
}
