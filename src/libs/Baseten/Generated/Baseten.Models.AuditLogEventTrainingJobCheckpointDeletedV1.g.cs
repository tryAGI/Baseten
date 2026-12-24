
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A training job checkpoint was deleted.
    /// </summary>
    public sealed partial class AuditLogEventTrainingJobCheckpointDeletedV1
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
        /// <default>"TRAINING_JOB_CHECKPOINT_DELETED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TRAINING_JOB_CHECKPOINT_DELETED";

        /// <summary>
        /// ID of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingJobCheckpointId { get; set; }

        /// <summary>
        /// Name of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CheckpointName { get; set; }

        /// <summary>
        /// ID of the training job that saved the checkpoint.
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
        /// What caused it: the checkpoint's TTL expired, or its job, project, team or Loops run was deleted. Null when someone deleted the checkpoint directly; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::Baseten.AuditLogCheckpointDeletionReasonV1? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobCheckpointDeletedV1" /> class.
        /// </summary>
        /// <param name="trainingProjectId">
        /// ID of the training project.
        /// </param>
        /// <param name="trainingProjectName">
        /// Name of the training project.
        /// </param>
        /// <param name="trainingJobCheckpointId">
        /// ID of the checkpoint.
        /// </param>
        /// <param name="checkpointName">
        /// Name of the checkpoint.
        /// </param>
        /// <param name="trainingJobId">
        /// ID of the training job that saved the checkpoint.
        /// </param>
        /// <param name="trainingJobName">
        /// Name of the training job, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="reason">
        /// What caused it: the checkpoint's TTL expired, or its job, project, team or Loops run was deleted. Null when someone deleted the checkpoint directly; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTrainingJobCheckpointDeletedV1(
            string trainingProjectId,
            string trainingProjectName,
            string trainingJobCheckpointId,
            string checkpointName,
            string trainingJobId,
            string? trainingJobName,
            global::Baseten.AuditLogCheckpointDeletionReasonV1? reason,
            string eventType = "TRAINING_JOB_CHECKPOINT_DELETED")
        {
            this.TrainingProjectId = trainingProjectId ?? throw new global::System.ArgumentNullException(nameof(trainingProjectId));
            this.TrainingProjectName = trainingProjectName ?? throw new global::System.ArgumentNullException(nameof(trainingProjectName));
            this.EventType = eventType;
            this.TrainingJobCheckpointId = trainingJobCheckpointId ?? throw new global::System.ArgumentNullException(nameof(trainingJobCheckpointId));
            this.CheckpointName = checkpointName ?? throw new global::System.ArgumentNullException(nameof(checkpointName));
            this.TrainingJobId = trainingJobId ?? throw new global::System.ArgumentNullException(nameof(trainingJobId));
            this.TrainingJobName = trainingJobName;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobCheckpointDeletedV1" /> class.
        /// </summary>
        public AuditLogEventTrainingJobCheckpointDeletedV1()
        {
        }

    }
}