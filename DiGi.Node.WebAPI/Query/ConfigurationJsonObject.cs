using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads a settings file written by hand as the JSON of one DiGi object.
        /// <para>The <c>_type</c> discriminator may be left out of the file; it is filled in. A missing or unreadable file answers null and is logged, so a caller falls back to its closed default.</para>
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <param name="type">The type the file describes.</param>
        /// <returns>The JSON object, or null when the file is missing, unreadable or not a JSON object.</returns>
        public static JsonObject? ConfigurationJsonObject(string? path, Type? type)
        {
            if (string.IsNullOrWhiteSpace(path) || type is null)
            {
                return null;
            }

            if (!File.Exists(path))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: no file at {Path}.", type.Name, path);
                return null;
            }

            try
            {
                if (JsonNode.Parse(File.ReadAllText(path)) is not JsonObject result)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Path} is not a JSON object.", type.Name, path);
                    return null;
                }

                result[Core.Constants.Serialization.PropertyName.Type] = Core.Query.FullTypeName(type);

                return result;
            }
            catch (Exception exception) when (exception is ArgumentException or JsonException or IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Path} could not be read ({Error}).", type.Name, path, exception.GetType().Name);
                return null;
            }
        }
    }
}
