using DiGi.Node.Classes;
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
        /// Loads the key of the operator routes from <c>NodeAdmin.json</c>.
        /// <para>Fails closed: a missing or unreadable file answers a configuration that denies every operator request. The key is never logged.</para>
        /// </summary>
        /// <param name="directory">The folder of the file.</param>
        /// <returns>The loaded configuration, or one that denies.</returns>
        public static NodeAdminConfiguration NodeAdminConfiguration(string? directory)
        {
            NodeAdminConfiguration result = new(false, null);

            string? path = string.IsNullOrWhiteSpace(directory) ? null : Path.Combine(directory, Constants.FileName.NodeAdminConfiguration);
            if (Query.ConfigurationJsonObject(path, typeof(NodeAdminConfiguration)) is not JsonObject jsonObject)
            {
                return result;
            }

            // A hand-written key names no type: the file stays free of discriminators (the class of the elements is known).
            if (jsonObject[nameof(DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.ReleaseKeys)] is JsonArray jsonArray)
            {
                foreach (JsonNode? jsonNode in jsonArray)
                {
                    if (jsonNode is JsonObject jsonObject_Key && !jsonObject_Key.ContainsKey(Core.Constants.Serialization.PropertyName.Type))
                    {
                        jsonObject_Key[Core.Constants.Serialization.PropertyName.Type] = Core.Query.FullTypeName(typeof(PackageKey));
                    }
                }
            }

            try
            {
                result = new NodeAdminConfiguration(jsonObject);
            }
            catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or InvalidCastException or ArgumentException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Path} holds a value that cannot be read ({Error}).", nameof(NodeAdminConfiguration), path!, exception.GetType().Name);
            }

            return result;
        }
    }
}
