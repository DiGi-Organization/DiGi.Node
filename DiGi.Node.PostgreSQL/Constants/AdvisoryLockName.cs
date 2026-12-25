namespace DiGi.Node.PostgreSQL.Constants
{
    /// <summary>
    /// The names of the advisory locks, hashed to their keys by the database.
    /// </summary>
    public static class AdvisoryLockName
    {
        /// <summary>
        /// Held while the tables are created, so two first runs do not create them at once.
        /// </summary>
        public const string Schema = "digi_node.schema";

        /// <summary>
        /// Held shared by every transaction that gives a job to a machine or takes its result, and alone by a stop, so a stop misses none of them.
        /// </summary>
        public const string Service = "digi_node.service";

        /// <summary>
        /// Held, together with the account id, while the limits of one account are counted and used, so two requests cannot both take the last place. The id 0 stands for everybody.
        /// </summary>
        public const string Account = "digi_node.account";

        /// <summary>
        /// Held, together with the id of the artifact, while its file is put in place or taken away, so the file and its row always belong together (18 §4.2).
        /// </summary>
        public const string Artifact = "digi_node.artifact";

        /// <summary>
        /// Held for the length of a timer pass, so only one host sweeps at a time (17 §7.2).
        /// </summary>
        public const string Sweep = "digi_node.sweep";

        /// <summary>
        /// The start of the lock one reader of a workflow's map holds while it numbers finished jobs.
        /// </summary>
        public const string MapSerial = "digi_node.map_serial:";

        /// <summary>
        /// The start of the lock a finishing job holds while the map rows of its workflow are counted.
        /// </summary>
        public const string MapRows = "digi_node.map_rows:";
    }
}
