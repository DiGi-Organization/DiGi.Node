using DiGi.Node.WebAPI.Classes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Interfaces
{
    /// <summary>
    /// A server step whose output a mapped step runs over, which can say beforehand how much that is (25 §3.2) and can give only the few elements of a trial run (25 §3.3).
    /// <para>Its <see cref="INodeServerStep.ExecuteAsync"/> gives a trial's elements only when the context says the run is a trial, the same ones every time for the same parameters.</para>
    /// </summary>
    public interface INodeSourceServerStep : INodeServerStep
    {
        /// <summary>
        /// Counts the elements and units a run with these parameters would have, with the same selection as the run itself and without reading what makes them large.
        /// </summary>
        /// <param name="parametersJson">The parameters of the step.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The count, or null when the parameters are not valid.</returns>
        Task<NodeSourceCount?> CountAsync(string parametersJson, CancellationToken cancellationToken);
    }
}
