using DiGi.GIS.PostgreSQL.Solar.Classes;
using System.Collections.Generic;
using System.Text.Json;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads from the parameters of a solve job the values that decide its results, so the server solves a sample with the same ones. A parameter left out keeps the default of the solver, as on the machine.
        /// </summary>
        /// <param name="parametersJson">The parameters the job was given, checked against the manifest of its script.</param>
        /// <returns>The options, or null when the parameters cannot be read.</returns>
        public static BuildingSolarRadiationSolveOptions? NodeSolarSolveOptions(string? parametersJson)
        {
            JsonDocument jsonDocument;
            try
            {
                jsonDocument = JsonDocument.Parse(string.IsNullOrWhiteSpace(parametersJson) ? "{}" : parametersJson!);
            }
            catch (JsonException)
            {
                return null;
            }

            using (jsonDocument)
            {
                if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return null;
                }

                BuildingSolarRadiationSolveOptions result = new() { Radii = [0, 50, 100] };

                if (jsonDocument.RootElement.TryGetProperty("radii", out JsonElement jsonElement_Radii) && jsonElement_Radii.ValueKind == JsonValueKind.Array)
                {
                    List<double> radii = [];
                    foreach (JsonElement jsonElement in jsonElement_Radii.EnumerateArray())
                    {
                        if (jsonElement.ValueKind != JsonValueKind.Number)
                        {
                            return null;
                        }

                        radii.Add(jsonElement.GetDouble());
                    }

                    result.Radii = radii;
                }

                // A whole number may be written as 400.0.
                if (jsonDocument.RootElement.TryGetProperty("receiverCountMax", out JsonElement jsonElement_Receiver) && jsonElement_Receiver.ValueKind == JsonValueKind.Number)
                {
                    result.ReceiverCountMax = (int)jsonElement_Receiver.GetDouble();
                }

                if (jsonDocument.RootElement.TryGetProperty("casterTriangleCountMax", out JsonElement jsonElement_Caster) && jsonElement_Caster.ValueKind == JsonValueKind.Number)
                {
                    result.CasterTriangleCountMax = (int)jsonElement_Caster.GetDouble();
                }

                return result;
            }
        }
    }
}
