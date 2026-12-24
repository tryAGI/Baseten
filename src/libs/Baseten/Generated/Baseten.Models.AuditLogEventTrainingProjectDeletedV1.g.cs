
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A training project and all of its jobs were deleted.
    /// </summary>
    public sealed partial class AuditLogEventTrainingProjectDeletedV1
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
        ///
        /// </summary>
        /// <default>"TRAINING_PROJECT_DELETED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TRAINING_PROJECT_DELETED";

        /// <summary>
        /// What caused it: the job or project was deleted, the team was deleted, or the organization was deactivated. Null when someone acted on it directly; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::Baseten.AuditLogTrainingLifecycleReasonV1? Reason { get; set; }

        /// <summary>
        /// How many checkpoints were deleted with the project's jobs. Empty on older entries.<br/>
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
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingProjectDeletedV1" /> class.
        /// </summary>
        /// <param name="trainingProjectId">
        /// ID of the training project.
        /// </param>
        /// <param name="trainingProjectName">
        /// Name of the training project.
        /// </param>
        /// <param name="reason">
        /// What caused it: the job or project was deleted, the team was deleted, or the organization was deactivated. Null when someone acted on it directly; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="deletedCheckpointCount">
        /// How many checkpoints were deleted with the project's jobs. Empty on older entries.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTrainingProjectDeletedV1(
            string trainingProjectId,
            string trainingProjectName,
            global::Baseten.AuditLogTrainingLifecycleReasonV1? reason,
            int? deletedCheckpointCount,
            string eventType = "TRAINING_PROJECT_DELETED")
        {
            this.TrainingProjectId = trainingProjectId ?? throw new global::System.ArgumentNullException(nameof(trainingProjectId));
            this.TrainingProjectName = trainingProjectName ?? throw new global::System.ArgumentNullException(nameof(trainingProjectName));
            this.EventType = eventType;
            this.Reason = reason;
            this.DeletedCheckpointCount = deletedCheckpointCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingProjectDeletedV1" /> class.
        /// </summary>
        public AuditLogEventTrainingProjectDeletedV1()
        {
        }

    }
}