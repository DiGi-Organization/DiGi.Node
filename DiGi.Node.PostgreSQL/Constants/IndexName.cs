namespace DiGi.Node.PostgreSQL.Constants
{
    /// <summary>
    /// The names of the indexes of the schema <c>node</c>.
    /// </summary>
    public static class IndexName
    {
        /// <summary>
        /// The index <c>idx_node_user_id</c>.
        /// </summary>
        public const string NodeUser = "idx_node_user_id";

        /// <summary>
        /// The index <c>idx_node_access_user_id</c>.
        /// </summary>
        public const string NodeAccessUser = "idx_node_access_user_id";

        /// <summary>
        /// The index <c>idx_node_access_node_id</c>.
        /// </summary>
        public const string NodeAccessNode = "idx_node_access_node_id";

        /// <summary>
        /// The index <c>idx_node_access_default</c>.
        /// </summary>
        public const string NodeAccessDefault = "idx_node_access_default";

        /// <summary>
        /// The index <c>idx_node_session_node_id</c>.
        /// </summary>
        public const string NodeSessionNode = "idx_node_session_node_id";

        /// <summary>
        /// The index <c>idx_job_user_id_created_at</c>.
        /// </summary>
        public const string JobUser = "idx_job_user_id_created_at";

        /// <summary>
        /// The index <c>idx_job_user_id_request_id</c>.
        /// </summary>
        public const string JobRequest = "idx_job_user_id_request_id";

        /// <summary>
        /// The index <c>idx_job_claim_order</c>.
        /// </summary>
        public const string JobClaimOrder = "idx_job_claim_order";

        /// <summary>
        /// The index <c>idx_job_lease</c>.
        /// </summary>
        public const string JobLease = "idx_job_lease";

        /// <summary>
        /// The index <c>idx_job_held</c>.
        /// </summary>
        public const string JobHeld = "idx_job_held";

        /// <summary>
        /// The index <c>idx_job_interrupted</c>.
        /// </summary>
        public const string JobInterrupted = "idx_job_interrupted";

        /// <summary>
        /// The index <c>idx_job_awaiting_approval</c>.
        /// </summary>
        public const string JobAwaitingApproval = "idx_job_awaiting_approval";

        /// <summary>
        /// The index <c>idx_job_package_id</c>.
        /// </summary>
        public const string JobPackage = "idx_job_package_id";

        /// <summary>
        /// The index <c>idx_job_job_token_hash</c>.
        /// </summary>
        public const string JobToken = "idx_job_job_token_hash";

        /// <summary>
        /// The index <c>idx_job_delivery_token_hash</c>.
        /// </summary>
        public const string JobDeliveryToken = "idx_job_delivery_token_hash";

        /// <summary>
        /// The index <c>idx_job_attempts</c>.
        /// </summary>
        public const string JobAttempts = "idx_job_attempts";

        /// <summary>
        /// The index <c>idx_job_claim_job_id</c>.
        /// </summary>
        public const string JobClaimJob = "idx_job_claim_job_id";

        /// <summary>
        /// The index <c>idx_job_claim_node_id</c>.
        /// </summary>
        public const string JobClaimNode = "idx_job_claim_node_id";

        /// <summary>
        /// The index <c>idx_event_recipient</c>.
        /// </summary>
        public const string EventRecipient = "idx_event_recipient";

        /// <summary>
        /// The index <c>idx_event_unread</c>.
        /// </summary>
        public const string EventUnread = "idx_event_unread";

        /// <summary>
        /// The index <c>idx_event_unsent</c>.
        /// </summary>
        public const string EventUnsent = "idx_event_unsent";

        /// <summary>
        /// The index <c>idx_event_node_id_created_at</c>.
        /// </summary>
        public const string EventNode = "idx_event_node_id_created_at";

        /// <summary>
        /// The index <c>idx_event_open_decision</c>.
        /// </summary>
        public const string EventOpenDecision = "idx_event_open_decision";

        /// <summary>
        /// The index <c>idx_service_stop_open</c>.
        /// </summary>
        public const string ServiceStopOpen = "idx_service_stop_open";

        /// <summary>
        /// The unique index <c>idx_alarm_open</c>: one open alarm for each key.
        /// </summary>
        public const string AlarmOpen = "idx_alarm_open";

        /// <summary>
        /// The index <c>idx_alarm_raised</c>.
        /// </summary>
        public const string AlarmRaised = "idx_alarm_raised";

        /// <summary>
        /// The index <c>idx_job_workflow_id_step_id</c>.
        /// </summary>
        public const string JobWorkflow = "idx_job_workflow_id_step_id";

        /// <summary>
        /// The index <c>idx_job_user_id_memo_key</c>.
        /// </summary>
        public const string JobMemo = "idx_job_user_id_memo_key";

        /// <summary>
        /// The index <c>idx_job_workflow_id_map_serial</c>.
        /// </summary>
        public const string JobMap = "idx_job_workflow_id_map_serial";

        /// <summary>
        /// The index <c>idx_artifact_ref_sha256</c>.
        /// </summary>
        public const string ArtifactReferenceArtifact = "idx_artifact_ref_sha256";

        /// <summary>
        /// The index <c>idx_artifact_ref_workflow_id</c>.
        /// </summary>
        public const string ArtifactReferenceWorkflow = "idx_artifact_ref_workflow_id";

        /// <summary>
        /// The index <c>idx_artifact_ref_expires_at</c>.
        /// </summary>
        public const string ArtifactReferenceExpiry = "idx_artifact_ref_expires_at";

        /// <summary>
        /// The index <c>idx_artifact_upload_user_id</c>.
        /// </summary>
        public const string ArtifactUploadUser = "idx_artifact_upload_user_id";

        /// <summary>
        /// The index <c>idx_artifact_upload_updated_at</c>.
        /// </summary>
        public const string ArtifactUploadUpdated = "idx_artifact_upload_updated_at";

        /// <summary>
        /// The index <c>idx_workflow_owner_user_id_created_at</c>.
        /// </summary>
        public const string WorkflowOwner = "idx_workflow_owner_user_id_created_at";

        /// <summary>
        /// The index <c>idx_workflow_owner_user_id_request_id</c>.
        /// </summary>
        public const string WorkflowRequest = "idx_workflow_owner_user_id_request_id";

        /// <summary>
        /// The index <c>idx_workflow_active</c>.
        /// </summary>
        public const string WorkflowActive = "idx_workflow_active";
    }
}
