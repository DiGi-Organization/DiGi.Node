using DiGi.Node.Classes;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads what a job really used from the body a machine sent (04 §4, D126). A measure never refuses a call: a value that is missing or unreadable is null, and the type named in the body is never used.
        /// </summary>
        /// <param name="jsonNode">The <c>Measures</c> part of the body, or null.</param>
        /// <returns>The measures, or null when the part is not an object.</returns>
        public static DiGi.Node.Classes.NodeJobMeasures? NodeJobMeasures(JsonNode? jsonNode)
        {
            if (jsonNode is not JsonObject jsonObject)
            {
                return null;
            }

            T? Measure<T>(string name) where T : struct
            {
                return jsonObject[name] is JsonValue jsonValue && jsonValue.TryGetValue(out T value) ? value : null;
            }

            return new DiGi.Node.Classes.NodeJobMeasures(
                Measure<int>(nameof(DiGi.Node.Classes.NodeJobMeasures.PeakMemoryMiB)),
                Measure<double>(nameof(DiGi.Node.Classes.NodeJobMeasures.CpuSeconds)),
                Measure<double>(nameof(DiGi.Node.Classes.NodeJobMeasures.RunSeconds)),
                Measure<long>(nameof(DiGi.Node.Classes.NodeJobMeasures.InputBytes)),
                Measure<long>(nameof(DiGi.Node.Classes.NodeJobMeasures.OutputBytes)),
                Measure<int>(nameof(DiGi.Node.Classes.NodeJobMeasures.GrantedThreads)),
                Measure<int>(nameof(DiGi.Node.Classes.NodeJobMeasures.SpeedSingle)),
                Measure<long>(nameof(DiGi.Node.Classes.NodeJobMeasures.Units)));
        }
    }
}
