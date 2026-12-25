using DiGi.Node.WebAPI.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the limits of the server's check for a solver version (07 §6.2, D100).
        /// <para>These are the starting values. They are replaced by the values the owner approves from a measurement on several processor types.</para>
        /// </summary>
        /// <param name="solverVersion">The solver version.</param>
        /// <returns>The limits, or null when none are set for this version, so that its results cannot be checked.</returns>
        public static NodeSolarTolerances? NodeSolarTolerances(int solverVersion)
        {
            return solverVersion == 1 ? new NodeSolarTolerances(0.99, 1, 1e-9, 1e-6, 1e-6, 1e-3, 1e-3, 1e-6) : null;
        }
    }
}
