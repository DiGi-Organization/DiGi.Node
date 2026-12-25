namespace DiGi.Node.PostgreSQL.Constants
{
    /// <summary>
    /// The names of the tables, with their schema.
    /// </summary>
    public static class TableName
    {
        /// <summary>
        /// The machines.
        /// </summary>
        public const string Node = "node.node";

        /// <summary>
        /// The accounts that may run jobs on a machine.
        /// </summary>
        public const string NodeAccess = "node.node_access";

        /// <summary>
        /// The pairings in progress.
        /// </summary>
        public const string Pairing = "node.pairing";

        /// <summary>
        /// The session tokens of the machines.
        /// </summary>
        public const string NodeSession = "node.node_session";

        /// <summary>
        /// The script packages.
        /// </summary>
        public const string Package = "node.package";

        /// <summary>
        /// The jobs.
        /// </summary>
        public const string Job = "node.job";

        /// <summary>
        /// The claim history of the jobs.
        /// </summary>
        public const string JobClaim = "node.job_claim";

        /// <summary>
        /// The log lines of the jobs.
        /// </summary>
        public const string JobLog = "node.job_log";

        /// <summary>
        /// The activity record.
        /// </summary>
        public const string Event = "node.event";

        /// <summary>
        /// The notification preferences of the accounts.
        /// </summary>
        public const string NotificationPreference = "node.notification_preference";

        /// <summary>
        /// The changed values of settings.
        /// </summary>
        public const string Setting = "node.setting";

        /// <summary>
        /// The stops of the whole service.
        /// </summary>
        public const string ServiceStop = "node.service_stop";

        /// <summary>
        /// The accounts that no longer exist and wait for their data to be deleted.
        /// </summary>
        public const string OrphanedAccount = "node.orphaned_account";

        /// <summary>
        /// The alarms of the service that are told to the operator (17 §3.6, D92).
        /// </summary>
        public const string Alarm = "node.alarm";

        /// <summary>
        /// The stored artifacts, one row for each content, without an owner.
        /// </summary>
        public const string Artifact = "node.artifact";

        /// <summary>
        /// What gives an account access to an artifact, one row for each account and artifact.
        /// </summary>
        public const string ArtifactReference = "node.artifact_ref";

        /// <summary>
        /// The unfinished uploads.
        /// </summary>
        public const string ArtifactUpload = "node.artifact_upload";

        /// <summary>
        /// The workflows.
        /// </summary>
        public const string Workflow = "node.workflow";

        /// <summary>
        /// The steps of the workflows.
        /// </summary>
        public const string WorkflowStep = "node.workflow_step";

        /// <summary>
        /// The sequence the finished jobs of maps are numbered from.
        /// </summary>
        public const string MapSerial = "node.map_serial";

        /// <summary>
        /// The permissions of the AI subjects (19 §7).
        /// </summary>
        public const string AiPermission = "node.ai_permission";

        /// <summary>
        /// The accounts whose AI models are all paused (19 §7).
        /// </summary>
        public const string AiPause = "node.ai_pause";

        /// <summary>
        /// The access tokens whose creation the owner was told about (17 §3.4).
        /// </summary>
        public const string AccessTokenNotice = "node.access_token_notice";

        /// <summary>
        /// The saved setups of the users (25 §6).
        /// </summary>
        public const string RunSetup = "node.run_setup";
    }
}
