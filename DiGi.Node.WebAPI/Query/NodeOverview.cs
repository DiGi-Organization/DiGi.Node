using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the row of the machine list for one machine (04 §6): an owner gets the machine with its load only while that is current (§3.5), a member only what 15 §7 allows. Both get the number of running jobs and what they reserve, which name no job and no account.
        /// </summary>
        /// <param name="nodeUserMachineResult">The machine with the account's grant.</param>
        /// <param name="nodeStatus">The status of the machine now.</param>
        /// <returns>The row.</returns>
        public static DiGi.Node.Classes.NodeOverview NodeOverview(this NodeUserMachineResult nodeUserMachineResult, NodeStatus nodeStatus)
        {
            DiGi.Node.Classes.Node node = nodeUserMachineResult.Node;

            if (nodeUserMachineResult.Role != NodeAccessRole.Owner)
            {
                return new DiGi.Node.Classes.NodeOverview(DiGi.Node.Query.MemberView(node), nodeStatus, NodeLoadLevel.Undefined, nodeUserMachineResult.Role, nodeUserMachineResult.IsDefault, nodeUserMachineResult.RunningJobCount, nodeUserMachineResult.ReservedThreads, nodeUserMachineResult.ReservedMemoryMiB);
            }

            int? cpuPercent = DiGi.Node.Query.CpuPercent(node, nodeStatus);

            // The memory in use follows the same rule as the load: an old value is never shown as current.
            bool loadIsCurrent = nodeStatus is NodeStatus.UpdateRequired or NodeStatus.WindowsTooOld or NodeStatus.SandboxCheckFailed or NodeStatus.Paused or NodeStatus.Busy or NodeStatus.Available;

            JsonObject jsonObject = node.ToJsonObject()!;
            jsonObject[nameof(DiGi.Node.Classes.Node.CpuPercent)] = cpuPercent;
            if (!loadIsCurrent)
            {
                jsonObject[nameof(DiGi.Node.Classes.Node.AvailableMemoryMiB)] = null;
            }

            return new DiGi.Node.Classes.NodeOverview(new DiGi.Node.Classes.Node(jsonObject), nodeStatus, DiGi.Node.Query.NodeLoadLevel(cpuPercent), nodeUserMachineResult.Role, nodeUserMachineResult.IsDefault, nodeUserMachineResult.RunningJobCount, nodeUserMachineResult.ReservedThreads, nodeUserMachineResult.ReservedMemoryMiB);
        }
    }
}
