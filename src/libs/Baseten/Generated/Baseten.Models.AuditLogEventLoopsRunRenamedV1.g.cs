
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Loops run was renamed.
    /// </summary>
    public sealed partial class AuditLogEventLoopsRunRenamedV1
    {
        /// <summary>
        /// ID of the Loops run.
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
        /// Base model the run trains.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BaseModel { get; set; }

        /// <summary>
        /// Dedicated or serverless, if the run has a scope.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public global::Baseten.AuditLogLoopsScopeV1? Scope { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"LOOPS_RUN_RENAMED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "LOOPS_RUN_RENAMED";

        /// <summary>
        /// Name of the Loops run before the change.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_loops_run_name")]
        public string? PreviousLoopsRunName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsRunRenamedV1" /> class.
        /// </summary>
        /// <param name="loopsRunId">
        /// ID of the Loops run.
        /// </param>
        /// <param name="baseModel">
        /// Base model the run trains.
        /// </param>
        /// <param name="loopsRunName">
        /// Name of the Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="scope">
        /// Dedicated or serverless, if the run has a scope.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="previousLoopsRunName">
        /// Name of the Loops run before the change.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventLoopsRunRenamedV1(
            string loopsRunId,
            string baseModel,
            string? loopsRunName,
            global::Baseten.AuditLogLoopsScopeV1? scope,
            string? previousLoopsRunName,
            string eventType = "LOOPS_RUN_RENAMED")
        {
            this.LoopsRunId = loopsRunId ?? throw new global::System.ArgumentNullException(nameof(loopsRunId));
            this.LoopsRunName = loopsRunName;
            this.BaseModel = baseModel ?? throw new global::System.ArgumentNullException(nameof(baseModel));
            this.Scope = scope;
            this.EventType = eventType;
            this.PreviousLoopsRunName = previousLoopsRunName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsRunRenamedV1" /> class.
        /// </summary>
        public AuditLogEventLoopsRunRenamedV1()
        {
        }

    }
}