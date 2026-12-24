
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Loops sampler was created.
    /// </summary>
    public sealed partial class AuditLogEventLoopsSamplerCreatedV1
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
        /// <default>"LOOPS_SAMPLER_CREATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "LOOPS_SAMPLER_CREATED";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsSamplerCreatedV1" /> class.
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
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventLoopsSamplerCreatedV1(
            string loopsSamplerId,
            string baseModel,
            global::Baseten.AuditLogLoopsScopeV1? scope,
            string? loopsRunId,
            string? loopsRunName,
            string eventType = "LOOPS_SAMPLER_CREATED")
        {
            this.LoopsSamplerId = loopsSamplerId ?? throw new global::System.ArgumentNullException(nameof(loopsSamplerId));
            this.BaseModel = baseModel ?? throw new global::System.ArgumentNullException(nameof(baseModel));
            this.Scope = scope;
            this.LoopsRunId = loopsRunId;
            this.LoopsRunName = loopsRunName;
            this.EventType = eventType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsSamplerCreatedV1" /> class.
        /// </summary>
        public AuditLogEventLoopsSamplerCreatedV1()
        {
        }

    }
}