
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Loops sampler was deactivated.
    /// </summary>
    public sealed partial class AuditLogEventLoopsSamplerDeactivatedV1
    {
        /// <summary>
        /// ID of the Loops sampler.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_sampler_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LoopsSamplerId { get; set; }

        /// <summary>
        /// Base model the sampler serves.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BaseModel { get; set; }

        /// <summary>
        /// Dedicated or serverless, if the sampler has a scope.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public global::Baseten.AuditLogLoopsScopeV1? Scope { get; set; }

        /// <summary>
        /// ID of the Loops run it samples from; null if standalone.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_run_id")]
        public string? LoopsRunId { get; set; }

        /// <summary>
        /// Name of that Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_run_name")]
        public string? LoopsRunName { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"LOOPS_SAMPLER_DEACTIVATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "LOOPS_SAMPLER_DEACTIVATED";

        /// <summary>
        /// What caused it: idle, failed, failed to start, preempted, replaced by a newer run on the same deployment, or the serverless model it used was retired. Null when someone deactivated it directly or the cause isn't recorded; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::Baseten.AuditLogLoopsDeactivationReasonV1? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsSamplerDeactivatedV1" /> class.
        /// </summary>
        /// <param name="loopsSamplerId">
        /// ID of the Loops sampler.
        /// </param>
        /// <param name="baseModel">
        /// Base model the sampler serves.
        /// </param>
        /// <param name="scope">
        /// Dedicated or serverless, if the sampler has a scope.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="loopsRunId">
        /// ID of the Loops run it samples from; null if standalone.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="loopsRunName">
        /// Name of that Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="reason">
        /// What caused it: idle, failed, failed to start, preempted, replaced by a newer run on the same deployment, or the serverless model it used was retired. Null when someone deactivated it directly or the cause isn't recorded; the actor says who.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventLoopsSamplerDeactivatedV1(
            string loopsSamplerId,
            string baseModel,
            global::Baseten.AuditLogLoopsScopeV1? scope,
            string? loopsRunId,
            string? loopsRunName,
            global::Baseten.AuditLogLoopsDeactivationReasonV1? reason,
            string eventType = "LOOPS_SAMPLER_DEACTIVATED")
        {
            this.LoopsSamplerId = loopsSamplerId ?? throw new global::System.ArgumentNullException(nameof(loopsSamplerId));
            this.BaseModel = baseModel ?? throw new global::System.ArgumentNullException(nameof(baseModel));
            this.Scope = scope;
            this.LoopsRunId = loopsRunId;
            this.LoopsRunName = loopsRunName;
            this.EventType = eventType;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsSamplerDeactivatedV1" /> class.
        /// </summary>
        public AuditLogEventLoopsSamplerDeactivatedV1()
        {
        }

    }
}