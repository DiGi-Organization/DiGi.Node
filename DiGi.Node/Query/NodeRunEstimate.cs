using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Estimates a run from the caller's own finished jobs, the amount of work and the free machines (25 §3.2, D127).
        /// <para>Each finished job gives one value of work per unit without the speed of its machine: <c>cpu_seconds × speed_single / units</c>. A step takes <c>units × work / Σ(speed_single × threads)</c> over the machines that get its jobs, the fastest first. The range goes from the 25th to the 75th percentile, and covers both when jobs with other granted threads disagree; steps run one after another, so their times add up. The bounds are rounded to 5 minutes under an hour and 10 minutes above.</para>
        /// <para>A step whose work is not counted, such as a single script, takes its elements as its units.</para>
        /// </summary>
        /// <param name="nodeRunSteps">The steps the machines run.</param>
        /// <returns>The estimate, without a range when a step has fewer than three finished jobs, no free machine or an unknown amount; null when no step runs on a machine.</returns>
        public static NodeRunEstimate? NodeRunEstimate(this IEnumerable<NodeRunStep>? nodeRunSteps)
        {
            List<NodeRunStep> nodeRunSteps_Run = [.. nodeRunSteps ?? []];
            if (nodeRunSteps_Run.Count == 0)
            {
                return null;
            }

            int? elementCount = nodeRunSteps_Run.TrueForAll(x => x.ElementCount is not null) ? nodeRunSteps_Run.Sum(x => x.ElementCount!.Value) : null;
            long? unitCount = nodeRunSteps_Run.Exists(x => x.UnitCount is not null) ? nodeRunSteps_Run.Sum(x => x.UnitCount ?? 0) : null;

            bool hasRange = true;
            double seconds_Minimum = 0;
            double seconds_Maximum = 0;
            double? bytes_Download = null;
            double? bytes_Upload = null;
            int? measureCount = null;
            List<NodeRunMachine> nodeRunMachines_Used = [];
            foreach (NodeRunStep nodeRunStep in nodeRunSteps_Run)
            {
                if (nodeRunStep.JobCount == 0)
                {
                    continue;
                }

                bool isUnit = nodeRunStep.UnitCount is not null && nodeRunStep.Measures.Count(x => x.Units > 0) >= Constants.Estimate.MeasureCountMin;
                List<NodeRunMeasure> nodeRunMeasures = [.. nodeRunStep.Measures.Where(x => x.CpuSeconds > 0 && x.SpeedSingle > 0 && x.GrantedThreads > 0 && (!isUnit || x.Units > 0)).Take(Constants.Estimate.MeasureCountMax)];
                measureCount = Math.Min(measureCount ?? int.MaxValue, nodeRunMeasures.Count);

                // The fastest machines take the jobs first; a step of one job runs on one machine.
                double capacity = 0;
                int jobCount_Left = nodeRunStep.JobCount ?? int.MaxValue;
                foreach (NodeRunMachine nodeRunMachine in nodeRunStep.Machines.OrderByDescending(x => (long)x.SpeedSingle * x.ThreadsPerJob))
                {
                    int slots = Math.Min(nodeRunMachine.JobSlots, jobCount_Left);
                    if (slots <= 0)
                    {
                        break;
                    }

                    capacity += (double)nodeRunMachine.SpeedSingle * nodeRunMachine.ThreadsPerJob * slots;
                    jobCount_Left -= slots;
                    if (!nodeRunMachines_Used.Exists(x => x.Name == nodeRunMachine.Name))
                    {
                        nodeRunMachines_Used.Add(nodeRunMachine);
                    }
                }

                double? amount = isUnit ? nodeRunStep.UnitCount : nodeRunStep.ElementCount;
                if (nodeRunStep.JobCount is null || amount is null || capacity <= 0 || nodeRunMeasures.Count < Constants.Estimate.MeasureCountMin)
                {
                    hasRange = false;
                    continue;
                }

                double Units(NodeRunMeasure nodeRunMeasure)
                {
                    return isUnit ? nodeRunMeasure.Units!.Value : Math.Max(1, nodeRunMeasure.ElementCount);
                }

                double Work(NodeRunMeasure nodeRunMeasure)
                {
                    return nodeRunMeasure.CpuSeconds * nodeRunMeasure.SpeedSingle / Units(nodeRunMeasure);
                }

                List<double> works = [.. nodeRunMeasures.Select(Work).OrderBy(x => x)];
                double work_Minimum = Percentile(works, 0.25);
                double work_Maximum = Percentile(works, 0.75);

                // A step that does not use its threads well shows it in its own history.
                List<double> medians = [.. nodeRunMeasures.GroupBy(x => x.GrantedThreads).Select(x => Percentile([.. x.Select(Work).OrderBy(x => x)], 0.5))];
                if (medians.Max() > medians.Min() * Constants.Estimate.DisagreementRatio)
                {
                    work_Minimum = Math.Min(work_Minimum, medians.Min());
                    work_Maximum = Math.Max(work_Maximum, medians.Max());
                }

                seconds_Minimum += amount.Value * work_Minimum / capacity;
                seconds_Maximum += amount.Value * work_Maximum / capacity;

                List<double> bytes_Input = [.. nodeRunMeasures.Where(x => x.InputBytes is not null).Select(x => x.InputBytes!.Value / Units(x)).OrderBy(x => x)];
                if (bytes_Input.Count != 0)
                {
                    bytes_Download = (bytes_Download ?? 0) + (amount.Value * Percentile(bytes_Input, 0.5));
                }

                List<double> bytes_Output = [.. nodeRunMeasures.Where(x => x.OutputBytes is not null).Select(x => x.OutputBytes!.Value / Units(x)).OrderBy(x => x)];
                if (bytes_Output.Count != 0)
                {
                    bytes_Upload = (bytes_Upload ?? 0) + (amount.Value * Percentile(bytes_Output, 0.5));
                }
            }

            return new NodeRunEstimate(
                elementCount,
                unitCount,
                hasRange ? Round(seconds_Minimum, false) : null,
                hasRange ? Round(seconds_Maximum, true) : null,
                nodeRunMachines_Used.Count,
                nodeRunMachines_Used.Count == 1 ? nodeRunMachines_Used[0].Name : null,
                measureCount ?? 0,
                hasRange && bytes_Download is not null ? (long)Math.Ceiling(bytes_Download.Value) : null,
                hasRange && bytes_Upload is not null ? (long)Math.Ceiling(bytes_Upload.Value) : null);

            // Between the two nearest values, so three measures already give a range.
            static double Percentile(List<double> values, double percentile)
            {
                double position = percentile * (values.Count - 1);
                int index = (int)position;

                return index + 1 < values.Count ? values[index] + ((values[index + 1] - values[index]) * (position - index)) : values[index];
            }

            static long Round(double seconds, bool isUpper)
            {
                int step = seconds < 3600 ? Constants.Estimate.ShortStepSeconds : Constants.Estimate.LongStepSeconds;
                double steps = seconds / step;

                return (long)(isUpper ? Math.Ceiling(steps) : Math.Floor(steps)) * step;
            }
        }
    }
}
