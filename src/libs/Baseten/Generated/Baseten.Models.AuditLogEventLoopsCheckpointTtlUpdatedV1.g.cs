
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Loops checkpoint's TTL was set or removed.
    /// </summary>
    public sealed partial class AuditLogEventLoopsCheckpointTtlUpdatedV1
    {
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
        /// <default>"LOOPS_CHECKPOINT_TTL_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "LOOPS_CHECKPOINT_TTL_UPDATED";

        /// <summary>
        /// ID of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LoopsCheckpointId { get; set; }

        /// <summary>
        /// ID of the Loops run that saved the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_run_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LoopsRunId { get; set; }

        /// <summary>
        /// Name of the Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_run_name")]
        public string? LoopsRunName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsCheckpointTtlUpdatedV1" /> class.
        /// </summary>
        /// <param name="checkpointName">
        /// Name of the checkpoint.
        /// </param>
        /// <param name="loopsCheckpointId">
        /// ID of the checkpoint.
        /// </param>
        /// <param name="loopsRunId">
        /// ID of the Loops run that saved the checkpoint.
        /// </param>
        /// <param name="expiresAt">
        /// When the checkpoint now expires, in ISO 8601. Null means it never expires.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="previousExpiresAt">
        /// When the checkpoint expired before the change, in ISO 8601. Null means never.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="loopsRunName">
        /// Name of the Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventLoopsCheckpointTtlUpdatedV1(
            string checkpointName,
            string loopsCheckpointId,
            string loopsRunId,
            string? expiresAt,
            string? previousExpiresAt,
            string? loopsRunName,
            string eventType = "LOOPS_CHECKPOINT_TTL_UPDATED")
        {
            this.CheckpointName = checkpointName ?? throw new global::System.ArgumentNullException(nameof(checkpointName));
            this.ExpiresAt = expiresAt;
            this.PreviousExpiresAt = previousExpiresAt;
            this.EventType = eventType;
            this.LoopsCheckpointId = loopsCheckpointId ?? throw new global::System.ArgumentNullException(nameof(loopsCheckpointId));
            this.LoopsRunId = loopsRunId ?? throw new global::System.ArgumentNullException(nameof(loopsRunId));
            this.LoopsRunName = loopsRunName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsCheckpointTtlUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventLoopsCheckpointTtlUpdatedV1()
        {
        }

    }
}