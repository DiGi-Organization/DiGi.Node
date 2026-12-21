using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the name a machine is shown under: the name it was given, and for an owner the Windows machine name when it has none. A member never learns the Windows name (15 §7).
        /// </summary>
        /// <param name="nodeUserMachineResult">The machine with the account's grant.</param>
        /// <returns>The name, or null when the account may see none.</returns>
        public static string? NodeMachineName(this NodeUserMachineResult nodeUserMachineResult)
        {
            return nodeUserMachineResult.Node.DisplayName ?? (nodeUserMachineResult.Role == NodeAccessRole.Owner ? nodeUserMachineResult.Node.MachineName : null);
        }
    }
}
