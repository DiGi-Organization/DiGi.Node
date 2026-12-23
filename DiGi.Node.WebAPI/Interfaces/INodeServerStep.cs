using DiGi.Node.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Interfaces
{
    /// <summary>
    /// A step of a workflow that the server itself runs (18 §7). It is code of a server release, not a package. Register it as a singleton of this interface.
    /// <para>One runs at a time on the whole server. It may be stopped and started again, so running it twice must not change more than running it once.</para>
    /// </summary>
    public interface INodeServerStep
    {
        /// <summary>
        /// Gets its name, which begins with <c>server.</c>, its version, its inputs and its outputs, declared as a package declares them. An input without a kind takes everything.
        /// </summary>
        PackageManifest PackageManifest { get; }

        /// <summary>
        /// Gets the longest time one run may take.
        /// </summary>
        TimeSpan Timeout { get; }

        /// <summary>
        /// Runs the step. It starts on the threads that hold the processor limit of server steps, and what it awaits returns to them unless it says <c>ConfigureAwait(false)</c>; parallel work must use <see cref="TaskScheduler.Current"/>. It must never block on a task.
        /// </summary>
        /// <param name="nodeServerStepContext">What it works on.</param>
        /// <param name="cancellationToken">Says that the time is over, or that the workflow or the service was stopped.</param>
        /// <returns>The outputs, or why it failed.</returns>
        Task<NodeServerStepResult> ExecuteAsync(NodeServerStepContext nodeServerStepContext, CancellationToken cancellationToken);
    }
}
