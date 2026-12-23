using DiGi.Node.Runtime.Enums;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Interfaces
{
    /// <summary>
    /// Defines everything a step package sees of the node that runs it. A step has no network, so there is no client here.
    /// <para>Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.</para>
    /// </summary>
    public interface INodeStepContext
    {
        /// <summary>
        /// Gets the inputs of the step by the names of its manifest.
        /// </summary>
        IReadOnlyDictionary<string, INodeStepInput> Inputs { get; }

        /// <summary>
        /// Gets the parameters of the step as JSON text, already checked against the schema of its manifest.
        /// </summary>
        string? ParametersJson { get; }

        /// <summary>
        /// Gets the token that is cancelled when the job must stop.
        /// </summary>
        CancellationToken CancellationToken { get; }

        /// <summary>
        /// Gets the folder the step may write to. It is deleted after the job.
        /// </summary>
        string? ScratchDirectory { get; }

        /// <summary>
        /// Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning. A checkpoint is complete in itself: nothing else of an earlier run is there.
        /// </summary>
        string? CheckpointJson { get; }

        /// <summary>
        /// Gets the folder of a tool package the manifest declares. A step may read it and start its programs, not write to it.
        /// </summary>
        /// <param name="toolName">The name of the tool without its version, for example energyplus.</param>
        /// <returns>The folder, or null when the manifest does not declare the tool.</returns>
        string? ToolDirectory(string toolName);

        /// <summary>
        /// Adds a DiGi object to an output. It throws when the manifest does not declare the output, and at a second object of an output that takes one.
        /// </summary>
        /// <param name="name">The name of the output in the manifest.</param>
        /// <param name="value">The object, an <c>ISerializableObject</c> of the DiGi.Core the package brings. This assembly references nothing, so it cannot name that type; the worker refuses any other object.</param>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>The task that ends when the object is stored on this machine.</returns>
        Task AddOutputAsync(string name, object value, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a file to an output. It throws when the manifest does not declare the output, and at a second file of an output that takes one.
        /// </summary>
        /// <param name="name">The name of the output in the manifest.</param>
        /// <param name="path">The file, inside <see cref="ScratchDirectory"/>. Its name becomes the label of the artifact.</param>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>The task that ends when the file is stored on this machine.</returns>
        Task AddOutputFileAsync(string name, string path, CancellationToken cancellationToken = default);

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
