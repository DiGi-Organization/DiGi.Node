namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the processor load to store for a reported one.
        /// </summary>
        /// <param name="cpuPercent">The reported load in percent.</param>
        /// <returns>The load, or null when it is missing or outside 0-100.</returns>
        public static int? CpuPercent(int? cpuPercent)
        {
            return cpuPercent is >= 0 and <= 100 ? cpuPercent : null;
        }

        /// <summary>
        /// Gets the processor load of a machine to show beside its status.
        /// </summary>
        /// <param name="node">The machine.</param>
        /// <param name="nodeStatus">The derived status of the machine.</param>
        /// <returns>The load, or null when it is unknown or the status means that the last value is old.</returns>
        public static int? CpuPercent(this Classes.Node? node, Enums.NodeStatus nodeStatus)
        {
            return nodeStatus switch
            {
                Enums.NodeStatus.UpdateRequired or Enums.NodeStatus.WindowsTooOld or Enums.NodeStatus.SandboxCheckFailed or Enums.NodeStatus.Paused or Enums.NodeStatus.Busy or Enums.NodeStatus.Available => CpuPercent(node?.CpuPercent),
                _ => null,
            };
        }
    }
}
