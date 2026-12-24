using DiGi.Core.Interfaces;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Runtime.Enums;
using DiGi.Node.Runtime.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// A step context for tests. It holds a step to the rules of the worker and records what the step does; it has no network, as the real one has none.
    /// <para>Make it with <see cref="Create.NodeStepTestContext"/>, which also makes its folder. Disposing it removes the folder.</para>
    /// <para>Not checked here: the types and media types of an output, and the size limits of a manifest.</para>
    /// </summary>
    public sealed class NodeStepTestContext : INodeStepContext, IDisposable
    {
        private readonly string directory;
        private readonly Dictionary<string, INodeStepInput> inputs;
        private readonly Lock @lock = new();
        private readonly List<NodeStepTestLog> nodeStepTestLogs = [];
        private readonly List<NodeStepTestOutput> nodeStepTestOutputs = [];
        private readonly List<NodeStepTestReport> nodeStepTestReports = [];
        private readonly Dictionary<string, PackagePort> packagePorts;
        private readonly Dictionary<string, string> toolDirectories;
        private string? checkpointJson_Saved;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestContext"/> class.
        /// </summary>
        /// <param name="directory">The folder of the context. It is removed with the context.</param>
        /// <param name="parametersJson">The parameters of the step as JSON text, or null.</param>
        /// <param name="inputs">The inputs by name, or null.</param>
        /// <param name="packagePorts">The outputs the manifest would declare, or null.</param>
        /// <param name="toolDirectories">The folders of the tools by their name without the version, or null.</param>
        /// <param name="checkpointJson">The checkpoint the job continues from, or null.</param>
        /// <param name="cancellationToken">The token the step sees.</param>
        public NodeStepTestContext(string directory, string? parametersJson, IEnumerable<KeyValuePair<string, NodeStepTestInput>>? inputs, IEnumerable<PackagePort>? packagePorts, IEnumerable<KeyValuePair<string, string>>? toolDirectories, string? checkpointJson, CancellationToken cancellationToken)
        {
            this.directory = directory;
            ScratchDirectory = Path.Combine(directory, "scratch");
            ParametersJson = parametersJson;
            this.inputs = (inputs ?? []).ToDictionary(x => x.Key, x => (INodeStepInput)x.Value, StringComparer.Ordinal);
            this.packagePorts = (packagePorts ?? []).ToDictionary(x => x.Name!, x => x, StringComparer.Ordinal);
            this.toolDirectories = new Dictionary<string, string>(toolDirectories ?? [], StringComparer.Ordinal);
            CheckpointJson = checkpointJson;
            CancellationToken = cancellationToken;
        }

        /// <inheritdoc/>
        public CancellationToken CancellationToken { get; }

        /// <summary>
        /// Gets the checkpoint the job continues from, or null. As on a machine, a checkpoint saved during the run does not change it: that one is <see cref="SavedCheckpointJson"/>.
        /// </summary>
        public string? CheckpointJson { get; }

        /// <inheritdoc/>
        public IReadOnlyDictionary<string, INodeStepInput> Inputs => inputs.AsReadOnly();

        /// <summary>
        /// Gets the log lines so far, in order.
        /// </summary>
        public IReadOnlyList<NodeStepTestLog> Logs
        {
            get
            {
                lock (@lock)
                {
                    return [.. nodeStepTestLogs];
                }
            }
        }

        /// <summary>
        /// Gets the objects and files added to the outputs so far, in the order of the calls.
        /// </summary>
        public IReadOnlyList<NodeStepTestOutput> Outputs
        {
            get
            {
                lock (@lock)
                {
                    return [.. nodeStepTestOutputs];
                }
            }
        }

        /// <inheritdoc/>
        public string? ParametersJson { get; }

        /// <summary>
        /// Gets the progress reports so far, in order. A machine sends only the last one of a short time.
        /// </summary>
        public IReadOnlyList<NodeStepTestReport> Reports
        {
            get
            {
                lock (@lock)
                {
                    return [.. nodeStepTestReports];
                }
            }
        }

        /// <summary>
        /// Gets the last checkpoint the step saved, or null. Give it to the next context to test that the step continues from it.
        /// </summary>
        public string? SavedCheckpointJson
        {
            get
            {
                lock (@lock)
                {
                    return checkpointJson_Saved;
                }
            }
        }

        /// <inheritdoc/>
        public string? ScratchDirectory { get; }

        /// <inheritdoc/>
        public Task AddOutputAsync(string name, object value, CancellationToken cancellationToken = default)
        {
            PackagePort packagePort = Port(name, NodeArtifactKind.Object);
            if (value is not ISerializableObject serializableObject)
            {
                throw new ArgumentException(string.Concat("An output takes only an ISerializableObject, and not ", value?.GetType().FullName ?? "null", "."), nameof(value));
            }

            ISerializableObject? serializableObject_Read = Core.Convert.ToDiGi<ISerializableObject>(Core.Convert.ToSystem_String(serializableObject))?.SingleOrDefault();
            if (serializableObject_Read?.GetType() != value.GetType())
            {
                throw new InvalidOperationException(string.Concat("The object of the type ", value.GetType().FullName, " could not be written and read back."));
            }

            cancellationToken.ThrowIfCancellationRequested();
            lock (@lock)
            {
                CheckCount(packagePort);
                nodeStepTestOutputs.Add(new NodeStepTestOutput(name, serializableObject_Read, null, null));
            }

            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task AddOutputFileAsync(string name, string path, CancellationToken cancellationToken = default)
        {
            PackagePort packagePort = Port(name, NodeArtifactKind.File);

            // A relative path means the folder of the step, whatever the current one is.
            string path_Full = Path.GetFullPath(path, ScratchDirectory!);
            if (!path_Full.StartsWith(string.Concat(ScratchDirectory, Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("An output file must lie in the folder of the step.", nameof(path));
            }

            cancellationToken.ThrowIfCancellationRequested();
            lock (@lock)
            {
                CheckCount(packagePort);

                // A copy, because the step may write to its file again.
                string path_Copy = Path.Combine(directory, nodeStepTestOutputs.Count.ToString(CultureInfo.InvariantCulture));
                File.Copy(path_Full, path_Copy, true);
                nodeStepTestOutputs.Add(new NodeStepTestOutput(name, null, Path.GetFileName(path_Full), path_Copy));
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Removes the folder of the context with everything in it.
        /// </summary>
        public void Dispose()
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }

        /// <inheritdoc/>
        public void Log(NodeLogLevel nodeLogLevel, string? template, params object?[] values)
        {
            lock (@lock)
            {
                nodeStepTestLogs.Add(new NodeStepTestLog(nodeLogLevel, template, values));
            }
        }

        /// <inheritdoc/>
        public void Report(long current, long? total = null, string? message = null)
        {
            lock (@lock)
            {
                nodeStepTestReports.Add(new NodeStepTestReport(current, total, message));
            }
        }

        /// <summary>
        /// Keeps a checkpoint in <see cref="SavedCheckpointJson"/>. It is kept before the token is looked at, because a stopping job passes a cancelled token with its last checkpoint.
        /// </summary>
        /// <param name="checkpointJson">The checkpoint as JSON text, at most 256 KiB.</param>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>True when it was kept; false when it is null, too large or no JSON.</returns>
        public Task<bool> SaveCheckpointAsync(string? checkpointJson, CancellationToken cancellationToken = default)
        {
            if (checkpointJson is null || Encoding.UTF8.GetByteCount(checkpointJson) > DiGi.Node.Constants.Limit.CheckpointJsonBytes)
            {
                return Task.FromResult(false);
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(checkpointJson);
            }
            catch (JsonException)
            {
                return Task.FromResult(false);
            }

            lock (@lock)
            {
                checkpointJson_Saved = checkpointJson;
            }

            return cancellationToken.IsCancellationRequested ? Task.FromCanceled<bool>(cancellationToken) : Task.FromResult(true);
        }

        /// <inheritdoc/>
        public string? ToolDirectory(string toolName)
        {
            return toolDirectories.GetValueOrDefault(toolName);
        }

        private void CheckCount(PackagePort packagePort)
        {
            if (packagePort.Count == PackagePortCount.One && nodeStepTestOutputs.Exists(x => x.Name == packagePort.Name))
            {
                throw new InvalidOperationException(string.Concat("The output ", packagePort.Name, " takes only one."));
            }
        }

        private PackagePort Port(string name, NodeArtifactKind nodeArtifactKind)
        {
            ArgumentNullException.ThrowIfNull(name);
            if (!packagePorts.TryGetValue(name, out PackagePort? result))
            {
                throw new ArgumentException(string.Concat("The test declares no output ", name, "."), nameof(name));
            }

            return result.Kind == nodeArtifactKind ? result : throw new ArgumentException(string.Concat("The output ", name, result.Kind == NodeArtifactKind.Object ? " takes objects and no files." : " takes files and no objects."), nameof(name));
        }
    }
}
