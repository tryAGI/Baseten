
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A training job checkpoint's TTL was set or removed.
    /// </summary>
    public sealed partial class AuditLogEventTrainingJobCheckpointTtlUpdatedV1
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
        /// Name of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CheckpointName { get; set; }

        /// <summary>
        /// When the checkpoint now expires, in ISO 8601. Null means it never expires.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// When the checkpoint expired before the change, in ISO 8601. Null means never.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_expires_at")]
        public string? PreviousExpiresAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"TRAINING_JOB_CHECKPOINT_TTL_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TRAINING_JOB_CHECKPOINT_TTL_UPDATED";

        /// <summary>
        /// ID of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingJobCheckpointId { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobCheckpointTtlUpdatedV1" /> class.
        /// </summary>
        /// <param name="trainingProjectId">
        /// ID of the training project.
        /// </param>
        /// <param name="trainingProjectName">
        /// Name of the training project.
        /// </param>
        /// <param name="checkpointName">
        /// Name of the checkpoint.
        /// </param>
        /// <param name="trainingJobCheckpointId">
        /// ID of the checkpoint.
        /// </param>
        /// <param name="trainingJobId">
        /// ID of the training job that saved the checkpoint.
        /// </param>
        /// <param name="expiresAt">
        /// When the checkpoint now expires, in ISO 8601. Null means it never expires.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="previousExpiresAt">
        /// When the checkpoint expired before the change, in ISO 8601. Null means never.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="trainingJobName">
        /// Name of the training job, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTrainingJobCheckpointTtlUpdatedV1(
            string trainingProjectId,
            string trainingProjectName,
            string checkpointName,
            string trainingJobCheckpointId,
            string trainingJobId,
            string? expiresAt,
            string? previousExpiresAt,
            string? trainingJobName,
            string eventType = "TRAINING_JOB_CHECKPOINT_TTL_UPDATED")
        {
            this.TrainingProjectId = trainingProjectId ?? throw new global::System.ArgumentNullException(nameof(trainingProjectId));
            this.TrainingProjectName = trainingProjectName ?? throw new global::System.ArgumentNullException(nameof(trainingProjectName));
            this.CheckpointName = checkpointName ?? throw new global::System.ArgumentNullException(nameof(checkpointName));
            this.ExpiresAt = expiresAt;
            this.PreviousExpiresAt = previousExpiresAt;
            this.EventType = eventType;
            this.TrainingJobCheckpointId = trainingJobCheckpointId ?? throw new global::System.ArgumentNullException(nameof(trainingJobCheckpointId));
            this.TrainingJobId = trainingJobId ?? throw new global::System.ArgumentNullException(nameof(trainingJobId));
            this.TrainingJobName = trainingJobName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobCheckpointTtlUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventTrainingJobCheckpointTtlUpdatedV1()
        {
        }

    }
}