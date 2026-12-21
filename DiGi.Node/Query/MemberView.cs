namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the copy of a machine a member of a shared machine may see (15 §7): the name it was given, its status input, its tray version and the hardware a member needs to choose it.
        /// <para>Removed: the Windows machine name and version, the accounts, the live load, the settings only the person at the machine decides about, and every date that tells when somebody uses it.</para>
        /// </summary>
        /// <param name="node">The machine as the server holds it.</param>
        /// <returns>The reduced copy, or null for null.</returns>
        public static Classes.Node? MemberView(this Classes.Node? node)
        {
            if (node is null)
            {
                return null;
            }

            // The benchmark runs when the computer is quiet, so its date says something about its use.
            Classes.BenchmarkSpecification? benchmarkSpecification = node.Specification?.Benchmark is Classes.BenchmarkSpecification benchmark
                ? new Classes.BenchmarkSpecification(benchmark.SingleThread, benchmark.MultiThread, benchmark.Threads, benchmark.Version, null)
                : null;

            Classes.NodeSpecification? nodeSpecification = node.Specification is Classes.NodeSpecification specification
                ? new Classes.NodeSpecification(specification.Cpu, specification.MemoryMiB, specification.Gpus, specification.FreeDiskGiB, null, null, null, null, specification.HasBattery, benchmarkSpecification)
                : null;

            return new Classes.Node(
                node.Id,
                0,
                null,
                Enums.NodeKeyKind.Undefined,
                null,
                null,
                node.DisplayName,
                node.AppVersion,
                null,
                node.RuntimeApi,
                nodeSpecification,
                null,
                null,
                node.MaxCpuPercent,
                null,
                null,
                null,
                null,
                node.DownKbps,
                null,
                null,
                node.State,
                Enums.NodeBusyReason.Undefined,
                false,
                false,
                null,
                null,
                null,
                null);
        }
    }
}
