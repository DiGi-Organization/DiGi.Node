using DiGi.Node.Classes;
using DiGi.Node.Runtime.Testing.Classes;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace DiGi.Node.Runtime.Testing
{
    public static partial class Create
    {
        /// <summary>
        /// Makes a step context for a test, with an empty folder of its own under the temporary one of the user. Dispose it to remove the folder.
        /// </summary>
        /// <param name="parametersJson">The parameters of the step as JSON text, or null.</param>
        /// <param name="inputs">The inputs by the names of the manifest, or null.</param>
        /// <param name="packagePorts">The outputs of the manifest, or null. The step can add to no other.</param>
        /// <param name="toolDirectories">The folders of the tools by their name without the version, or null.</param>
        /// <param name="checkpointJson">The checkpoint the job continues from, or null.</param>
        /// <param name="cancellationToken">The token the step sees.</param>
        /// <returns>The context.</returns>
        public static NodeStepTestContext NodeStepTestContext(string? parametersJson = null, IEnumerable<KeyValuePair<string, NodeStepTestInput>>? inputs = null, IEnumerable<PackagePort>? packagePorts = null, IEnumerable<KeyValuePair<string, string>>? toolDirectories = null, string? checkpointJson = null, CancellationToken cancellationToken = default)
        {
            NodeStepTestContext result = new(Directory.CreateTempSubdirectory("DiGi.Node.Step.").FullName, parametersJson, inputs, packagePorts, toolDirectories, checkpointJson, cancellationToken);
            Directory.CreateDirectory(result.ScratchDirectory!);
            return result;
        }
    }
}
