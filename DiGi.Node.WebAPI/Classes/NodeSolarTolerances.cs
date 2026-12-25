namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// How much a result of a machine may differ from the server's own solve, for one solver version (07 §6.2, D100). The owner approves the final values from a measurement on several processor types.
    /// </summary>
    public class NodeSolarTolerances
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSolarTolerances"/> class.
        /// </summary>
        /// <param name="percentile">The share of the values of a sample that must be within the percentile limits.</param>
        /// <param name="shadingFactorSteps">The number of steps of 1/255 no hourly shading factor may differ by more than.</param>
        /// <param name="visibility_Percentile">The percentile limit of the visibility, absolute.</param>
        /// <param name="visibility_Maximum">The limit no visibility may differ by more than, absolute.</param>
        /// <param name="surfaceValue_Percentile">The percentile limit of a value of a surface, relative.</param>
        /// <param name="surfaceValue_Maximum">The limit no value of a surface may differ by more than, relative.</param>
        /// <param name="buildingEnergy_Maximum">The limit no energy of a building may differ by more than, relative.</param>
        /// <param name="nearZero">The absolute difference below which two values count as equal.</param>
        public NodeSolarTolerances(double percentile, int shadingFactorSteps, double visibility_Percentile, double visibility_Maximum, double surfaceValue_Percentile, double surfaceValue_Maximum, double buildingEnergy_Maximum, double nearZero)
        {
            Percentile = percentile;
            ShadingFactorSteps = shadingFactorSteps;
            Visibility_Percentile = visibility_Percentile;
            Visibility_Maximum = visibility_Maximum;
            SurfaceValue_Percentile = surfaceValue_Percentile;
            SurfaceValue_Maximum = surfaceValue_Maximum;
            BuildingEnergy_Maximum = buildingEnergy_Maximum;
            NearZero = nearZero;
        }

        /// <summary>
        /// Gets the limit no energy of a building may differ by more than, relative.
        /// </summary>
        public double BuildingEnergy_Maximum { get; }

        /// <summary>
        /// Gets the absolute difference below which two values count as equal.
        /// </summary>
        public double NearZero { get; }

        /// <summary>
        /// Gets the share of the values of a sample that must be within the percentile limits.
        /// </summary>
        public double Percentile { get; }

        /// <summary>
        /// Gets the number of steps of 1/255 no hourly shading factor may differ by more than. A step is possible on an honest machine: a value halfway between two steps rounds either way.
        /// </summary>
        public int ShadingFactorSteps { get; }

        /// <summary>
        /// Gets the limit no value of a surface may differ by more than, relative.
        /// </summary>
        public double SurfaceValue_Maximum { get; }

        /// <summary>
        /// Gets the percentile limit of a value of a surface, relative.
        /// </summary>
        public double SurfaceValue_Percentile { get; }

        /// <summary>
        /// Gets the limit no visibility may differ by more than, absolute.
        /// </summary>
        public double Visibility_Maximum { get; }

        /// <summary>
        /// Gets the percentile limit of the visibility, absolute.
        /// </summary>
        public double Visibility_Percentile { get; }
    }
}
