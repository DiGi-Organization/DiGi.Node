using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the verdict of a script on a machine with the live values the claim also reads: the machine's budget, whether it runs on battery and its measured connection (06 §2.1).
        /// </summary>
        /// <param name="nodeUserMachineResult">The machine.</param>
        /// <param name="packageManifest">The script.</param>
        /// <returns>The verdict and what the machine lacks.</returns>
        public static DiGi.Node.Classes.NodeFitResult NodeFitResult(this NodeUserMachineResult nodeUserMachineResult, PackageManifest? packageManifest)
        {
            DiGi.Node.Classes.Node node = nodeUserMachineResult.Node;

            return DiGi.Node.Query.NodeFitResult(node.Specification, packageManifest?.Requirements, node.MaxCpuPercent ?? 0, node.OnBattery, node.RunOnBattery, node.DownKbps);
        }
    }
}
