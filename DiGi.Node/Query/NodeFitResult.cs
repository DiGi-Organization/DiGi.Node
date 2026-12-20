using DiGi.Node.Classes;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the verdict whether a machine can run a package. The claim of the server applies the minimums in SQL, so a change here needs the same change there.
        /// </summary>
        /// <param name="nodeSpecification">The specification of the machine. Without one nothing fits.</param>
        /// <param name="packageRequirements">The requirements of the package, or null when it has none.</param>
        /// <param name="maxCpuPercent">The processor share for jobs in percent, set at the machine.</param>
        /// <param name="onBattery">The live answer whether the machine is on battery; null counts as no, because a desktop reports none.</param>
        /// <param name="runOnBattery">The setting at the machine whether jobs run on battery; null counts as no.</param>
        /// <param name="downKbps">The measured download speed in kbit/s, or null when it is not measured.</param>
        /// <returns>The verdict with every unmet value, minimums first.</returns>
        public static Classes.NodeFitResult NodeFitResult(this NodeSpecification? nodeSpecification, PackageRequirements? packageRequirements, int maxCpuPercent, bool? onBattery = null, bool? runOnBattery = null, int? downKbps = null)
        {
            if (nodeSpecification is null)
            {
                return new Classes.NodeFitResult(Enums.NodeFit.DoesNotFit, [new NodeFitItem(null, true, null, null, "Machine has not reported its specification yet")]);
            }

            MachineRequirement? minimum = packageRequirements?.Minimum;

            List<NodeFitItem> nodeFitItems = nodeSpecification.NodeFitItems(minimum, true, maxCpuPercent);

            if (onBattery == true && (runOnBattery != true || minimum?.AllowOnBattery == false))
            {
                nodeFitItems.Add(new NodeFitItem(nameof(MachineRequirement.AllowOnBattery), true, null, null, runOnBattery == true ? "The script does not run on battery" : "The machine is on battery and runs no jobs on battery"));
            }

            bool fitsMinimum = nodeFitItems.Count == 0;

            nodeFitItems.AddRange(nodeSpecification.NodeFitItems(packageRequirements?.Recommended, false, maxCpuPercent, downKbps));

            Enums.NodeFit nodeFit = !fitsMinimum ? Enums.NodeFit.DoesNotFit : nodeFitItems.Count > 0 ? Enums.NodeFit.BelowRecommended : Enums.NodeFit.Fits;

            return new Classes.NodeFitResult(nodeFit, nodeFitItems);
        }
    }
}
