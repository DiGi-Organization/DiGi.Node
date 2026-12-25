using DiGi.GIS.PostgreSQL.Solar;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the parameters of the steps <c>server.gis.buildingtiles</c> and <c>server.gis.epw</c>. Both take the same ones, so a workflow gives them the same values; the weather step uses the county parts only.
        /// </summary>
        /// <param name="parametersJson">The parameters as JSON text: <c>countyIds</c> (1 to 50, each counted once) and, with a default each, <c>radii</c>, <c>selection</c> (the number of a <c>BuildingSelection</c>, not <c>Undefined</c>), <c>includeUnknownAge</c>, <c>buildingCountMax</c>, <c>tileSize</c> and <c>receiverCountMax</c>.</param>
        /// <returns>The parameters, or null when one is unknown, of another type or out of range, or <c>countyIds</c> is missing.</returns>
        public static Classes.NodeBuildingTilesParameters? NodeBuildingTilesParameters(string? parametersJson)
        {
            if (string.IsNullOrWhiteSpace(parametersJson))
            {
                return null;
            }

            JsonDocument jsonDocument;
            try
            {
                jsonDocument = JsonDocument.Parse(parametersJson);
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

                List<int>? countyIds = null;
                List<int>? radii = [0, 50, 100];
                BuildingSelection selection = BuildingSelection.Missing;
                bool includeUnknownAge = false;
                int? buildingCountMax = null;
                int tileSize = Constants.BuildingTiles.DefaultTileSize;
                int receiverCountMax = Constants.BuildingTiles.DefaultReceiverCount;

                foreach (JsonProperty jsonProperty in jsonDocument.RootElement.EnumerateObject())
                {
                    JsonElement jsonElement = jsonProperty.Value;
                    int value;
                    switch (jsonProperty.Name)
                    {
                        case "countyIds":
                            countyIds = Integers(jsonElement, int.MinValue, int.MaxValue, Constants.BuildingTiles.CountyParts);
                            if (countyIds is null)
                            {
                                return null;
                            }

                            break;

                        case "radii":
                            radii = Integers(jsonElement, 0, Constants.BuildingTiles.Radius, Constants.BuildingTiles.Radii);
                            if (radii is null)
                            {
                                return null;
                            }

                            break;

                        case "selection" when TryGetInteger(jsonElement, (int)BuildingSelection.Missing, (int)BuildingSelection.All, out value):
                            selection = (BuildingSelection)value;
                            break;

                        case "includeUnknownAge" when jsonElement.ValueKind is JsonValueKind.True or JsonValueKind.False:
                            includeUnknownAge = jsonElement.GetBoolean();
                            break;

                        case "buildingCountMax" when jsonElement.ValueKind == JsonValueKind.Null:
                            buildingCountMax = null;
                            break;

                        case "buildingCountMax" when TryGetInteger(jsonElement, 1, int.MaxValue, out value):
                            buildingCountMax = value;
                            break;

                        case "tileSize" when TryGetInteger(jsonElement, Constants.BuildingTiles.MinTileSize, Constants.BuildingTiles.MaxTileSize, out value):
                            tileSize = value;
                            break;

                        case "receiverCountMax" when TryGetInteger(jsonElement, int.MinValue, int.MaxValue, out value):
                            receiverCountMax = value;
                            break;

                        default:
                            return null;
                    }
                }

                return countyIds is null ? null : new Classes.NodeBuildingTilesParameters(countyIds, radii.Select(x => (double)x).SolarSolveRadii()!, selection, includeUnknownAge, buildingCountMax, tileSize, receiverCountMax);
            }

            // A whole number may be written as 50.0, as in the check of the package.
            static bool TryGetInteger(JsonElement jsonElement, int min, int max, out int value)
            {
                bool result = jsonElement.ValueKind == JsonValueKind.Number && jsonElement.TryGetDouble(out double number) && number >= min && number <= max && number == Math.Floor(number);
                value = result ? (int)jsonElement.GetDouble() : 0;
                return result;
            }

            // The limit is one of the written values, so a long list of the same value is refused too.
            static List<int>? Integers(JsonElement jsonElement, int min, int max, int countMax)
            {
                if (jsonElement.ValueKind != JsonValueKind.Array || jsonElement.GetArrayLength() == 0 || jsonElement.GetArrayLength() > countMax)
                {
                    return null;
                }

                List<int> result = [];
                foreach (JsonElement jsonElement_Item in jsonElement.EnumerateArray())
                {
                    if (!TryGetInteger(jsonElement_Item, min, max, out int value))
                    {
                        return null;
                    }

                    if (!result.Contains(value))
                    {
                        result.Add(value);
                    }
                }

                return result;
            }
        }
    }
}
