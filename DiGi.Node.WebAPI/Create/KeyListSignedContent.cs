using DiGi.Node.Classes;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Loads the signed list of server keys from <c>keylist.json</c> in the folder of the releases. The server has no release key and does not check the signature; each tray does.
        /// </summary>
        /// <param name="directory">The folder of the releases.</param>
        /// <returns>The signed list, or null when the file is missing or cannot be read, or lacks its content or signature.</returns>
        public static NodeSignedContent? KeyListSignedContent(string? directory)
        {
            string? path = string.IsNullOrWhiteSpace(directory) ? null : Path.Combine(directory, Constants.FileName.KeyList);

            // Until the first list is published there is none, which is no fault: nothing is logged.
            if (!File.Exists(path) || Query.ConfigurationJsonObject(path, typeof(NodeSignedContent)) is not JsonObject jsonObject)
            {
                return null;
            }

            try
            {
                NodeSignedContent result = new(jsonObject);

                return string.IsNullOrWhiteSpace(result.Content) || result.Signature is null ? null : result;
            }
            catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or InvalidCastException or ArgumentException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Path} holds a value that cannot be read ({Error}).", nameof(NodeSignedContent), path!, exception.GetType().Name);
                return null;
            }
        }
    }
}
