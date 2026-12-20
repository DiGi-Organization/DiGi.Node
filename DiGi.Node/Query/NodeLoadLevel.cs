namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the level of a processor load.
        /// </summary>
        /// <param name="cpuPercent">The load in percent.</param>
        /// <returns>Low below 60 %, elevated below 85 %, otherwise high; <see cref="Enums.NodeLoadLevel.Undefined"/> when the load is missing or outside 0-100.</returns>
        public static Enums.NodeLoadLevel NodeLoadLevel(int? cpuPercent)
        {
            return CpuPercent(cpuPercent) switch
            {
                null => Enums.NodeLoadLevel.Undefined,
                < 60 => Enums.NodeLoadLevel.Low,
                < 85 => Enums.NodeLoadLevel.Elevated,
                _ => Enums.NodeLoadLevel.High,
            };
        }
    }
}
