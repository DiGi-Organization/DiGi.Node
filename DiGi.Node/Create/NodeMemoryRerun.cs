using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Says whether a job that needed more memory can be run again: with twice its limit, at most the signed upper end, when one of the machines gives a job that much (25 §2, D126).
        /// </summary>
        /// <param name="memoryMiB">The limit the job had, in MiB.</param>
        /// <param name="memoryMaxMiB">The upper end of the signed manifest, or null when the script has none or is a user's.</param>
        /// <param name="budgetMemoryMiBs">The memory each machine the job may go to gives its jobs, in MiB.</param>
        /// <returns>The answer, or null when the limit of the job is not known.</returns>
        public static NodeMemoryRerun? NodeMemoryRerun(int memoryMiB, int? memoryMaxMiB, IEnumerable<int>? budgetMemoryMiBs)
        {
            if (memoryMiB <= 0)
            {
                return null;
            }

            if (memoryMaxMiB is not int memoryMiB_Max)
            {
                return new NodeMemoryRerun(memoryMiB, false, "This script cannot be given more memory.");
            }

            if (memoryMiB >= memoryMiB_Max)
            {
                return new NodeMemoryRerun(memoryMiB, false, $"The script already had the most it may use, {GigabyteText(memoryMiB)}.");
            }

            int memoryMiB_Next = (int)Math.Min(2L * memoryMiB, memoryMiB_Max);

            return (budgetMemoryMiBs ?? []).Any(x => x >= memoryMiB_Next)
                ? new NodeMemoryRerun(memoryMiB_Next, true, null)
                : new NodeMemoryRerun(memoryMiB_Next, false, $"None of your machines gives a job {GigabyteText(memoryMiB_Next)}. Raise the memory budget of one of them in DiGi Node.");

            static string GigabyteText(int value)
            {
                return $"{(value / 1024.0).ToString("0.#", CultureInfo.InvariantCulture)} GB";
            }
        }
    }
}
