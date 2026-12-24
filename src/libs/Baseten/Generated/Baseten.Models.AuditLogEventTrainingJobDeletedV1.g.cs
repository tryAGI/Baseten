
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A training job was deleted.
    /// </summary>
    public sealed partial class AuditLogEventTrainingJobDeletedV1
    {
        /// <summary>
        /// ID of the training project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingProjectId { get; set; }

        /// <summary>
        /// Name of the training project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_project_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingProjectName { get; set; }

        /// <summary>
        /// ID of the training job.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingJobId { get; set; }

        /// <summary>
        /// Name of the training job, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_name")]
        public string? TrainingJobName { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"TRAINING_JOB_DELETED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TRAINING_JOB_DELETED";

        /// <summary>
        /// What caused it: the job or project was deleted, the team was deleted, or the organization was deactivated. Null when someone acted on it directly; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::Baseten.AuditLogTrainingLifecycleReasonV1? Reason { get; set; }

        /// <summary>
        /// How many checkpoints were deleted with the job. Empty on older entries.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted_checkpoint_count")]
        public int? DeletedCheckpointCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobDeletedV1" /> class.
        /// </summary>
        /// <param name="trainingProjectId">
        /// ID of the training project.
        /// </param>
        /// <param name="trainingProjectName">
        /// Name of the training project.
        /// </param>
        /// <param name="trainingJobId">
        /// ID of the training job.
        /// </param>
        /// <param name="trainingJobName">
        /// Name of the training job, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="reason">
        /// What caused it: the job or project was deleted, the team was deleted, or the organization was deactivated. Null when someone acted on it directly; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="deletedCheckpointCount">
        /// How many checkpoints were deleted with the job. Empty on older entries.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTrainingJobDeletedV1(
            string trainingProjectId,
            string trainingProjectName,
            string trainingJobId,
            string? trainingJobName,
            global::Baseten.AuditLogTrainingLifecycleReasonV1? reason,
            int? deletedCheckpointCount,
            string eventType = "TRAINING_JOB_DELETED")
        {
            this.TrainingProjectId = trainingProjectId ?? throw new global::System.ArgumentNullException(nameof(trainingProjectId));
            this.TrainingProjectName = trainingProjectName ?? throw new global::System.ArgumentNullException(nameof(trainingProjectName));
            this.TrainingJobId = trainingJobId ?? throw new global::System.ArgumentNullException(nameof(trainingJobId));
            this.TrainingJobName = trainingJobName;
            this.EventType = eventType;
            this.Reason = reason;
            this.DeletedCheckpointCount = deletedCheckpointCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobDeletedV1" /> class.
        /// </summary>
        public AuditLogEventTrainingJobDeletedV1()
        {
        }

    }
}