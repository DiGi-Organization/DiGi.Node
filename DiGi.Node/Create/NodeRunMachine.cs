using DiGi.Node.Classes;
using System;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Counts what a free machine does with the jobs of one step: the threads it would grant each, as the claim does, and how many it runs at once within its budget (25 §3.2).
        /// </summary>
        /// <param name="name">The name of the machine.</param>
        /// <param name="speedSingle">Its single-thread score, or null when it was not measured.</param>
        /// <param name="nodeBudget">What the machine gives jobs.</param>
        /// <param name="packageManifest">The package of the step.</param>
        /// <param name="memoryLimitMiB">A raised memory limit of the job, or null for the limit of the package.</param>
        /// <returns>The machine, or null when it was not measured or takes no job of the package.</returns>
        public static NodeRunMachine? NodeRunMachine(string? name, int? speedSingle, NodeBudget? nodeBudget, PackageManifest? packageManifest, int? memoryLimitMiB = null)
        {
            if (speedSingle is not > 0 || nodeBudget?.Threads is not > 0 || packageManifest is null)
            {
                return null;
            }

            int threads = nodeBudget.Threads.Value;
            int threadsPreferred = packageManifest.Resources?.PreferredThreads is int value && value > 0 ? Math.Min(value, threads) : threads;
            int threadsPerJob = Math.Max(Math.Max(1, packageManifest.Resources?.MinThreads ?? 1), threadsPreferred);
            if (threadsPerJob > threads)
            {
                return null;
            }

            int jobSlots = threads / threadsPerJob;
            int memoryMiB = memoryLimitMiB ?? packageManifest.Limits?.MemoryMiB ?? 0;
            if (memoryMiB > 0)
            {
                jobSlots = Math.Min(jobSlots, (nodeBudget.MemoryMiB ?? 0) / memoryMiB);
            }

            if (nodeBudget.MaxConcurrentJobs is int maxConcurrentJobs && maxConcurrentJobs > 0)
            {
                jobSlots = Math.Min(jobSlots, maxConcurrentJobs);
            }

            return jobSlots > 0 ? new NodeRunMachine(name, speedSingle.Value, threadsPerJob, jobSlots) : null;
        }
    }
}
