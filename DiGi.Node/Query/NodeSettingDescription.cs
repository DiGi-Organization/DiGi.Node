namespace DiGi.Node
{
    /// <summary>
    /// Provides read-only queries for the objects of DiGi Node.
    /// </summary>
    public static partial class Query
    {
        /// <summary>
        /// Gets what a setting means, in one line (<c>24 - Settings.md</c>, sections 2 and 3). A setting that a route lists has a meaning; a setting only the person at the machine changes has none here.
        /// </summary>
        /// <param name="key">The key of the setting (<see cref="Classes.NodeSettingDefinition.Key"/>).</param>
        /// <returns>The meaning, or null for no key, an unknown key and a setting at the machine.</returns>
        public static string? NodeSettingDescription(string? key)
        {
            return key switch
            {
                "nodes.maxPerAccount" => "Machines per account",
                "nodes.maxMembers" => "Members per machine",
                "jobs.maxActive" => "Queued and running jobs per account",
                "jobs.maxPerHour" => "New jobs per account and hour",
                "jobs.waitingDays" => "A job that no machine takes ends after this time",
                "jobs.resumeWindowMinutes" => "The job of a silent machine is kept for it alone",
                "jobs.resumeLimitHours" => "A machine can take its job back for at most this time",
                "workflows.maxRunning" => "Running workflows per account",
                "workflows.maxJobsPerStep" => "Jobs of one mapped step",
                "workflows.deadlineDays" => "A workflow ends at the latest after this time",
                "packages.oldVersionDays" => "An old version of a system package stays usable",
                "trial.elements" => "Elements of a trial run",
                "setups.maxPerAccount" => "Saved setups per account",
                "estimates.maxPerHour" => "Estimates per account and hour",
                "explorer.maxVariants" => "Variants of one exploration",
                "scripts.maxCompilesPerHour" => "Validating and saving own scripts per hour",
                "artifacts.quotaGB" => "Stored files per account",
                "artifacts.totalGB" => "Stored files of all accounts",
                "artifacts.floorGB" => "Free disk space that always stays, in GB; the larger of the two floors counts",
                "artifacts.floorPercent" => "Free disk space that always stays, in percent; the larger of the two floors counts",
                "steps.cpuPercent" => "Processors a server step may use",
                "steps.maxWaiting" => "Waiting server steps per account",
                "heartbeat.maxWaitSeconds" => "How long a heartbeat is held open; 0 turns long polling off",
                "heartbeat.nextSeconds" => "Heartbeat without long polling",
                "results.spotCheckPercent" => "Results the server calculates again, per machine",
                "results.spotCheckMinimum" => "Buildings the server calculates again per machine, at least",
                "retention.jobDays" => "Finished jobs, their results and logs are kept",
                "retention.outputDays" => "Final output files are kept, unless pinned",
                "retention.intermediateDays" => "Intermediate files of a finished workflow are kept",
                "retention.eventDays" => "The activity feed is kept",
                "notify.longJobMinutes" => "Own choice: a finished job counts as long after this time",
                "notify.cannotStartMinutes" => "Own choice: tell that a job cannot start after this time",
                "ai.approvalHours" => "Own choice: how long a request of an assistant waits for approval",
                _ => null,
            };
        }
    }
}
