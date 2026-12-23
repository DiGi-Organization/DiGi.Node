namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the conditions that decide whether a job may run on the claiming machine, for the claim statement, where <c>j</c> is the job, <c>p</c> its package and <c>a</c> the access row of its account.
        /// <para>Both places of the claim that need them take them from here, so they cannot differ (05 §4). The same rules answer the fit routes of the web in <see cref="DiGi.Node.Query.NodeFitResult"/>. A value the machine could not report is null, which never passes a minimum.</para>
        /// </summary>
        /// <param name="threads">The parameter that holds the threads the job may take.</param>
        /// <param name="memoryMiB">The parameter that holds the memory the job may take.</param>
        /// <param name="diskGiB">The parameter that holds the disk space the job may take.</param>
        /// <returns>The conditions, joined with AND.</returns>
        public static string NodeFitCondition(string threads, string memoryMiB, string diskGiB)
        {
            return $@"(j.allowed_node_ids IS NULL OR @node_id = ANY (j.allowed_node_ids))
                AND (j.handed_back_at IS NULL OR j.handed_back_node_id IS DISTINCT FROM @node_id OR j.handed_back_at < now() - @hand_back_hold)
                AND p.runtime_api <= @runtime_api
                AND (@step_allowed OR COALESCE((p.manifest ->> 'Kind')::integer, 0) <> {(int)DiGi.Node.Enums.PackageKind.Step})
                AND (p.trust = 1 OR a.role = 1 OR a.allow_user_packages)
                AND (NOT p.requires_write OR a.allow_write)
                AND (a.role = 1 OR NOT COALESCE(p.manifest -> 'Capabilities' ? '{DiGi.Node.Constants.Capability.FilesReadUserPicked}', false))
                AND (p.min_logical_processors IS NULL OR p.min_logical_processors <= @usable_processors)
                AND (p.min_memory_mib IS NULL OR p.min_memory_mib <= @memory_mib)
                AND (p.min_free_disk_gib IS NULL OR p.min_free_disk_gib <= @free_disk_gib)
                AND (NOT p.requires_gpu OR @gpu_memory_mib >= COALESCE(p.min_gpu_memory_mib, 0))
                AND (p.min_benchmark_multi_thread IS NULL OR p.min_benchmark_multi_thread <= @benchmark_multi_thread)
                AND (NOT @on_battery OR (@run_on_battery AND p.allow_on_battery))
                AND p.min_threads <= {threads}
                AND COALESCE(j.memory_limit_mib, p.memory_limit_mib) <= {memoryMiB}
                AND COALESCE(p.min_free_disk_gib, 0) <= {diskGiB}";
        }
    }
}
