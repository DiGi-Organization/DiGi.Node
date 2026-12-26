using DiGi.Geometry.Spatial.Classes;
using DiGi.GIS.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether a machine sent exactly the surfaces of a building that the server's own model has (07 §6.2): each of them once, with possible values and facing where the model says, and none missing.
        /// <para>It holds for every result, not only for the sample the server solves again: a missing surface or a wrong direction would falsify the sums of the building and its statistics by direction.</para>
        /// </summary>
        /// <param name="surfaceSolarRadiations">The surfaces the machine sent.</param>
        /// <param name="normals">The outward unit normal of each receiving surface of the server's model, by its reference.</param>
        /// <param name="tolerance">The largest difference of a coordinate of a normal.</param>
        /// <returns>True when the surfaces are those of the model; false also for a model without receiving surfaces.</returns>
        public static bool IsNodeSolarSurfaceSetValid(this IReadOnlyCollection<SurfaceSolarRadiation>? surfaceSolarRadiations, IReadOnlyDictionary<string, Vector3D>? normals, double tolerance = DiGi.Core.Constants.Tolerance.Distance)
        {
            if (surfaceSolarRadiations is null || normals is null || normals.Count == 0 || surfaceSolarRadiations.Count != normals.Count)
            {
                return false;
            }

            HashSet<string> references = new(StringComparer.Ordinal);
            foreach (SurfaceSolarRadiation surfaceSolarRadiation in surfaceSolarRadiations)
            {
                if (!surfaceSolarRadiation.IsNodeSolarSurfaceValid()
                    || !normals.TryGetValue(surfaceSolarRadiation.Reference!, out Vector3D? normal)
                    || !normal.AlmostEquals(surfaceSolarRadiation.Normal, tolerance)
                    || !references.Add(surfaceSolarRadiation.Reference!))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
