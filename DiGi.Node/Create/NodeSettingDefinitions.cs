using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node
{
    /// <summary>
    /// Provides static factory methods for the objects of DiGi Node.
    /// </summary>
    public static partial class Create
    {
        /// <summary>
        /// Creates the list of all settings with their defaults and ranges. The list is code, not data: without any stored value every limit has its agreed value. Keys are added, never renamed.
        /// <para>Every call returns a fresh list.</para>
        /// </summary>
        /// <returns>The settings of the operator, the free choices of a user and the settings at the machine, in the order the documents list them.</returns>
        public static List<NodeSettingDefinition> NodeSettingDefinitions()
        {
            NodeSettingSource[] platform = [NodeSettingSource.Platform];
            NodeSettingSource[] platform_Account = [NodeSettingSource.Platform, NodeSettingSource.Account];
            NodeSettingSource[] platform_User = [NodeSettingSource.Platform, NodeSettingSource.User];
            NodeSettingSource[] user = [NodeSettingSource.User];
            NodeSettingSource[] machine = [];

            return
            [
                // Accounts, jobs and workflows
                new NodeSettingDefinition("nodes.maxPerAccount", "machines", 10, 1, 100, null, platform_Account, false),
                new NodeSettingDefinition("nodes.maxMembers", "members", 20, 1, 100, null, platform, false),
                new NodeSettingDefinition("jobs.maxActive", "jobs", 20, 1, 200, null, platform_Account, false),
                new NodeSettingDefinition("jobs.maxPerHour", "jobs", 60, 1, 1000, null, platform_Account, false),
                new NodeSettingDefinition("jobs.waitingDays", "days", 7, 2, 30, null, platform, false),
                new NodeSettingDefinition("jobs.resumeWindowMinutes", "minutes", 10, 5, 30, null, platform, false),
                new NodeSettingDefinition("jobs.resumeLimitHours", "hours", 24, 1, 168, null, platform, false),
                new NodeSettingDefinition("workflows.maxRunning", "workflows", 5, 1, 20, null, platform_Account, false),
                new NodeSettingDefinition("workflows.maxJobsPerStep", "jobs", 2000, 10, 10000, null, platform, false),
                new NodeSettingDefinition("workflows.deadlineDays", "days", 7, 1, 30, null, platform, false),
                new NodeSettingDefinition("packages.oldVersionDays", "days", 30, 0, 180, null, platform, false),
                new NodeSettingDefinition("trial.elements", "elements", 3, 1, 10, null, platform, false),
                new NodeSettingDefinition("setups.maxPerAccount", "setups", 50, 1, 500, null, platform_Account, false),
                new NodeSettingDefinition("estimates.maxPerHour", "estimates", 60, 10, 600, null, platform, false),
                new NodeSettingDefinition("explorer.maxVariants", "variants", 200, 10, 2000, null, platform_Account, false),
                new NodeSettingDefinition("scripts.maxCompilesPerHour", "compiles", 30, 1, 60, null, platform_Account, false),

                // Storage and server load
                new NodeSettingDefinition("artifacts.quotaGB", "GB", 20, 1, 1000, null, platform_Account, false),
                new NodeSettingDefinition("artifacts.totalGB", "GB", 100, 10, 10000, null, platform, false),
                new NodeSettingDefinition("artifacts.floorGB", "GB", 50, 20, 1000, null, platform, false),
                new NodeSettingDefinition("artifacts.floorPercent", "%", 10, 5, 50, null, platform, false),
                new NodeSettingDefinition("steps.cpuPercent", "%", 25, 5, 50, null, platform, false),
                new NodeSettingDefinition("steps.maxWaiting", "steps", 20, 1, 100, null, platform, false),
                new NodeSettingDefinition("heartbeat.maxWaitSeconds", "seconds", 10, 0, 60, null, platform, false),
                new NodeSettingDefinition("heartbeat.nextSeconds", "seconds", 15, 5, 60, null, platform, false),
                new NodeSettingDefinition("results.spotCheckPercent", "%", 2, 2, 100, null, platform, false),
                new NodeSettingDefinition("results.spotCheckMinimum", "buildings", 5, 5, 100, null, platform, false),

                // How long data is kept; a user may go down to 14 days
                new NodeSettingDefinition("retention.jobDays", "days", 90, 30, 365, 14, platform_User, false),
                new NodeSettingDefinition("retention.outputDays", "days", 90, 14, 365, 14, platform_User, false),
                new NodeSettingDefinition("retention.intermediateDays", "days", 7, 1, 30, null, platform, false),
                new NodeSettingDefinition("retention.eventDays", "days", 90, 30, 365, null, platform, false),

                // Free choices of a user
                new NodeSettingDefinition("notify.longJobMinutes", "minutes", 30, 5, 720, null, user, true),
                new NodeSettingDefinition("notify.cannotStartMinutes", "minutes", 2, 2, 60, null, user, true),
                new NodeSettingDefinition("ai.approvalHours", "hours", 24, 1, 72, null, user, true),

                // At the machine: only the person there changes these, so no stored value counts
                new NodeSettingDefinition("MaxCpuPercent", "%", 75, 10, 90, null, machine, false),
                new NodeSettingDefinition("MaxMemoryPercent", "%", 60, 10, 80, null, machine, false),
                new NodeSettingDefinition("MinFreeMemoryGiB", "GiB", 4, 2, 64, null, machine, false),
                new NodeSettingDefinition("MaxDataDiskGiB", "GiB", 50, 10, 2000, null, machine, false),
                new NodeSettingDefinition("MinFreeDiskGiB", "GiB", 20, 20, 500, null, machine, false),
                new NodeSettingDefinition("PackageCacheGiB", "GiB", 2, 1, 50, null, machine, false),
                new NodeSettingDefinition("ArtifactCacheGiB", "GiB", 5, 1, 500, null, machine, false),
                new NodeSettingDefinition("MaxConcurrentJobs", "jobs", 0, 0, 64, null, machine, false),
                new NodeSettingDefinition("IdleMinutes", "minutes", 5, 1, 60, null, machine, false),
                new NodeSettingDefinition("InUseCpuPercent", "%", 10, 5, 50, null, machine, false),
                new NodeSettingDefinition("StopOnBatteryPercent", "%", 30, 20, 80, null, machine, false),
                new NodeSettingDefinition("QuietWhileWorking", "switch", 0, 0, 1, null, machine, false),
                new NodeSettingDefinition("LogDays", "days", 14, 7, 90, null, machine, false),
            ];
        }
    }
}
