using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the workflow definitions the service offers: every <c>*.json</c> file of the folder that a release key signed for this purpose (18 §3.2). Any other file is logged and left out.
        /// </summary>
        /// <param name="directory">The folder of the definitions, or null for none.</param>
        /// <param name="packageKeys">The release keys the service trusts.</param>
        /// <returns>The definitions, each with the SHA-256 of its signed text; of two with one name and version only the first.</returns>
        public static List<(NodeWorkflow NodeWorkflow, string Sha256)> NodeWorkflowDefinitions(string? directory, IEnumerable<PackageKey>? packageKeys)
        {
            List<(NodeWorkflow NodeWorkflow, string Sha256)> result = [];
            if (directory is null || !Directory.Exists(directory))
            {
                return result;
            }

            foreach (string path in Directory.EnumerateFiles(directory, "*.json").Order(StringComparer.OrdinalIgnoreCase))
            {
                NodeSignedContent? nodeSignedContent = null;
                try
                {
                    nodeSignedContent = Query.ConfigurationJsonObject(path, typeof(NodeSignedContent)) is JsonObject jsonObject ? new NodeSignedContent(jsonObject) : null;
                }
                catch (Exception exception)
                {
                    // The reader throws a different type for each kind of damage. One bad file must not hide the others.
                    Serilog.Modify.Log(exception, "{Method}: {Path} cannot be read", nameof(NodeWorkflowDefinitions), path);
                    continue;
                }

                if (!nodeSignedContent.TryGetSignedContent(DiGi.Node.Constants.SignaturePurpose.Workflow, packageKeys, out NodeWorkflow? nodeWorkflow) || nodeWorkflow is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: {Path} is not signed by a release key and is ignored", nameof(NodeWorkflowDefinitions), path);
                    continue;
                }

                if (result.Exists(x => x.NodeWorkflow.Name == nodeWorkflow.Name && x.NodeWorkflow.Version == nodeWorkflow.Version))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: {Path} repeats a name and version and is ignored", nameof(NodeWorkflowDefinitions), path);
                    continue;
                }

                result.Add((nodeWorkflow, System.Convert.ToHexStringLower(SHA256.HashData(System.Convert.FromBase64String(nodeSignedContent!.Content!)))));
            }

            return result;
        }
    }
}
