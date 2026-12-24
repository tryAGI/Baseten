
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Loops checkpoint was deleted.
    /// </summary>
    public sealed partial class AuditLogEventLoopsCheckpointDeletedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"LOOPS_CHECKPOINT_DELETED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "LOOPS_CHECKPOINT_DELETED";

        /// <summary>
        /// ID of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LoopsCheckpointId { get; set; }

        /// <summary>
        /// Name of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CheckpointName { get; set; }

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
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsCheckpointDeletedV1" /> class.
        /// </summary>
        /// <param name="loopsCheckpointId">
        /// ID of the checkpoint.
        /// </param>
        /// <param name="checkpointName">
        /// Name of the checkpoint.
        /// </param>
        /// <param name="loopsRunId">
        /// ID of the Loops run that saved the checkpoint.
        /// </param>
        /// <param name="loopsRunName">
        /// Name of the Loops run, if it has one.<br/>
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
        public AuditLogEventLoopsCheckpointDeletedV1(
            string loopsCheckpointId,
            string checkpointName,
            string loopsRunId,
            string? loopsRunName,
            global::Baseten.AuditLogCheckpointDeletionReasonV1? reason,
            string eventType = "LOOPS_CHECKPOINT_DELETED")
        {
            this.EventType = eventType;
            this.LoopsCheckpointId = loopsCheckpointId ?? throw new global::System.ArgumentNullException(nameof(loopsCheckpointId));
            this.CheckpointName = checkpointName ?? throw new global::System.ArgumentNullException(nameof(checkpointName));
            this.LoopsRunId = loopsRunId ?? throw new global::System.ArgumentNullException(nameof(loopsRunId));
            this.LoopsRunName = loopsRunName;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsCheckpointDeletedV1" /> class.
        /// </summary>
        public AuditLogEventLoopsCheckpointDeletedV1()
        {
        }

    }
}