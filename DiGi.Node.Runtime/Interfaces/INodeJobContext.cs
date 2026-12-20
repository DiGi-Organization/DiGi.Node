using DiGi.Node.Runtime.Enums;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Interfaces
{
    /// <summary>
    /// Defines everything a task package sees of the node that runs it.
    /// <para>Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.</para>
    /// </summary>
    public interface INodeJobContext
    {
        /// <summary>
        /// Gets the input of the job as JSON text.
        /// </summary>
        string? InputJson { get; }

        /// <summary>
        /// Gets the token that is cancelled when the job must stop.
        /// </summary>
        CancellationToken CancellationToken { get; }

        /// <summary>
        /// Gets the client whose requests go through the broker of the tray, or null when the node has no broker. The worker itself has no network.
        /// </summary>
        HttpClient? HttpClient { get; }

        /// <summary>
        /// Gets the folder the job may write to. It is deleted after the job.
        /// </summary>
        string? ScratchDirectory { get; }

        /// <summary>
        /// Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning.
        /// </summary>
        string? CheckpointJson { get; }

        /// <summary>
        /// Reports the progress of the job.
        /// </summary>
        /// <param name="current">The number of finished units.</param>
        /// <param name="total">The number of all units, or null when it is unknown.</param>
        /// <param name="message">The message for the user.</param>
        void Report(long current, long? total = null, string? message = null);

        /// <summary>
        /// Writes a line to the log of the job.
        /// </summary>
        /// <param name="nodeLogLevel">The level of the line.</param>
        /// <param name="template">The message template with named placeholders.</param>
        /// <param name="values">The values of the placeholders, in order.</param>
        void Log(NodeLogLevel nodeLogLevel, string? template, params object?[] values);

        /// <summary>
        /// Saves a checkpoint from which the job can continue on any machine.
        /// </summary>
        /// <param name="checkpointJson">The checkpoint as JSON text, at most 256 KiB.</param>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>True when the tray accepted the checkpoint for delivery; false when it is null, too large, or the job is ending.</returns>
        Task<bool> SaveCheckpointAsync(string? checkpointJson, CancellationToken cancellationToken = default);
    }
}
