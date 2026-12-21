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
        /// Loads the description of the current installer from <c>release.json</c> in the folder of the releases.
        /// </summary>
        /// <param name="directory">The folder of the releases.</param>
        /// <returns>The release, or null when the file is missing or cannot be read, or names no version.</returns>
        public static NodeRelease? NodeRelease(string? directory)
        {
            string? path = string.IsNullOrWhiteSpace(directory) ? null : Path.Combine(directory, Constants.FileName.NodeRelease);
            if (Query.ConfigurationJsonObject(path, typeof(NodeRelease)) is not JsonObject jsonObject)
            {
                return null;
            }

            try
            {
                NodeRelease result = new(jsonObject);

                return string.IsNullOrWhiteSpace(result.Version) ? null : result;
            }
            catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or InvalidCastException or ArgumentException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Path} holds a value that cannot be read ({Error}).", nameof(NodeRelease), path!, exception.GetType().Name);
                return null;
            }
        }
    }
}
