using DiGi.GIS.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether the values of a surface a machine sent are possible at all: visibilities from 0 to 1, finite radiation values that are not negative, and shading factors of a whole reference year.
        /// </summary>
        /// <param name="surfaceSolarRadiation">The surface.</param>
        /// <returns>True when the values are in their ranges.</returns>
        public static bool IsNodeSolarSurfaceValid(this SurfaceSolarRadiation? surfaceSolarRadiation)
        {
            if (surfaceSolarRadiation is null || string.IsNullOrWhiteSpace(surfaceSolarRadiation.Reference) || surfaceSolarRadiation.Normal is null)
            {
                return false;
            }

            if (surfaceSolarRadiation.ShadingFactors?.Length != GIS.Analytical.Solar.Constants.Default.SolarReferenceHourCount)
            {
                return false;
            }

            // Every comparison with NaN is false, so a range test refuses it.
            static bool IsInRange(double value, double maximum) => value >= 0 && value <= maximum;

            return IsInRange(surfaceSolarRadiation.Area, double.MaxValue) && surfaceSolarRadiation.Area > 0
                && IsInRange(surfaceSolarRadiation.SkyVisibility, 1)
                && IsInRange(surfaceSolarRadiation.GroundVisibility, 1)
                && IsInRange(surfaceSolarRadiation.Irradiation, double.MaxValue)
                && IsInRange(surfaceSolarRadiation.IrradiationUnshaded, double.MaxValue)
                && IsInRange(surfaceSolarRadiation.Beam, double.MaxValue)
                && IsInRange(surfaceSolarRadiation.Diffuse, double.MaxValue)
                && IsInRange(surfaceSolarRadiation.Ground, double.MaxValue)
                && IsInRange(surfaceSolarRadiation.Energy, double.MaxValue);
        }
    }
}
