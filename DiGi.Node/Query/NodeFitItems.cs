using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets every value of one requirement a machine does not meet. An unknown value of the machine never meets a requirement, except the download speed, which is not compared until it is measured.
        /// <para>The battery is not part of this, because it is a live value: see <see cref="NodeFitResult"/>.</para>
        /// </summary>
        /// <param name="nodeSpecification">The specification of the machine.</param>
        /// <param name="machineRequirement">The requirement, or null when there is none.</param>
        /// <param name="isMinimum">The answer whether the requirement is a minimum. The download speed is compared only in a recommendation.</param>
        /// <param name="maxCpuPercent">The processor share for jobs in percent, set at the machine.</param>
        /// <param name="downKbps">The measured download speed in kbit/s, or null when it is not measured.</param>
        /// <returns>The unmet values; empty when there are none.</returns>
        public static List<NodeFitItem> NodeFitItems(this NodeSpecification? nodeSpecification, MachineRequirement? machineRequirement, bool isMinimum, int maxCpuPercent, int? downKbps = null)
        {
            List<NodeFitItem> result = [];
            if (machineRequirement is null)
            {
                return result;
            }

            // Whole numbers only, rounded down, exactly as the claim calculates it.
            long? usableProcessors = nodeSpecification?.Cpu?.LogicalProcessors is int logicalProcessors ? (long)logicalProcessors * maxCpuPercent / 100 : null;

            List<(string Requirement, string Text, string Unit, long? Required, long? Actual)> values =
            [
                (nameof(MachineRequirement.LogicalProcessors), "usable processor threads", string.Empty, machineRequirement.LogicalProcessors, usableProcessors),
                (nameof(MachineRequirement.MemoryMiB), "memory", " MiB", machineRequirement.MemoryMiB, nodeSpecification?.MemoryMiB),
                (nameof(MachineRequirement.FreeDiskGiB), "free disk space", " GiB", machineRequirement.FreeDiskGiB, nodeSpecification?.FreeDiskGiB),
                (nameof(MachineRequirement.BenchmarkMultiThread), "benchmark score", string.Empty, machineRequirement.BenchmarkMultiThread, nodeSpecification?.Benchmark?.MultiThread),
            ];

            if (machineRequirement.Gpu == true || machineRequirement.GpuMemoryMiB is not null)
            {
                int? gpuMemoryMiB = nodeSpecification?.Gpus?.Where(x => x.Direct3D12 == true).Max(x => x.DedicatedMemoryMiB);
                if (machineRequirement.GpuMemoryMiB is int gpuMemoryMiB_Required)
                {
                    values.Add((nameof(MachineRequirement.GpuMemoryMiB), "GPU memory with Direct3D 12", " MiB", gpuMemoryMiB_Required, gpuMemoryMiB));
                }
                else if (gpuMemoryMiB is null)
                {
                    result.Add(new NodeFitItem(nameof(MachineRequirement.Gpu), isMinimum, null, null, "Needs a GPU with Direct3D 12 and known memory"));
                }
            }

            if (!isMinimum && downKbps is not null)
            {
                values.Add((nameof(MachineRequirement.DownKbps), "download speed", " kbit/s", machineRequirement.DownKbps, downKbps));
            }

            foreach ((string requirement, string text, string unit, long? required, long? actual) in values)
            {
                if (required is null || actual >= required)
                {
                    continue;
                }

                string actualText = actual is null ? "unknown" : string.Format(CultureInfo.InvariantCulture, "{0}{1}", actual, unit);
                string message = string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2} of {3}{4}", isMinimum ? "Not enough" : "Below recommended", text, actualText, required, unit);
                result.Add(new NodeFitItem(requirement, isMinimum, required, actual, message));
            }

            return result;
        }
    }
}
