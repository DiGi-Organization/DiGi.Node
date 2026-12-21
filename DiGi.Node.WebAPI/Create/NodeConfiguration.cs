using DiGi.Node.WebAPI.Classes;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Loads the settings of the service from <c>Node.json</c>.
        /// <para>Fails closed: a missing or unreadable file answers settings with the service switched off.</para>
        /// </summary>
        /// <param name="directory">The folder of the file.</param>
        /// <returns>The loaded settings, or ones that switch the service off.</returns>
        public static NodeConfiguration NodeConfiguration(string? directory)
        {
            NodeConfiguration result = new(false, null, null, null, null, null, null, null);

            string? path = string.IsNullOrWhiteSpace(directory) ? null : Path.Combine(directory, Constants.FileName.NodeConfiguration);
            if (Query.ConfigurationJsonObject(path, typeof(NodeConfiguration)) is not JsonObject jsonObject)
            {
                return result;
            }

            try
            {
                result = new NodeConfiguration(jsonObject);
            }
            catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or InvalidCastException or ArgumentException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Path} holds a value that cannot be read ({Error}).", nameof(NodeConfiguration), path!, exception.GetType().Name);
            }

            return result;
        }
    }
}
