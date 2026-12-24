
#nullable enable

namespace Baseten
{
    /// <summary>
    /// One run of a sandbox schedule.<br/>
    /// Example: {"id":"00000000000000000042","schedule_id":"schedule-0","sandbox_name":"baseten-api-review-0916","status":"SUCCEEDED","status_code":200,"executed_at":"2026-09-17T08:00:00Z","process_name":"training-job-42","timeout":3600}
    /// </summary>
    public sealed partial class SandboxScheduleExecutionV1
    {
        /// <summary>
        /// Identifier of the run, unique in its schedule.<br/>
        /// Example: 00000000000000000042
        /// </summary>
        /// <example>00000000000000000042</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Schedule the run belongs to.<br/>
        /// Example: schedule-0
        /// </summary>
        /// <example>schedule-0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ScheduleId { get; set; }

        /// <summary>
        /// Sandbox the command ran in.<br/>
        /// Example: baseten-api-review-0916
        /// </summary>
        /// <example>baseten-api-review-0916</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SandboxName { get; set; }

        /// <summary>
        /// Whether the sandbox accepted the command. It does not report whether the command itself succeeded.<br/>
        /// Example: SUCCEEDED
        /// </summary>
        /// <example>SUCCEEDED</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.SandboxScheduleExecutionStatusV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.SandboxScheduleExecutionStatusV1 Status { get; set; }

        /// <summary>
        /// HTTP status the sandbox answered when the command was submitted, 0 when it could not be reached.<br/>
        /// Example: 200
        /// </summary>
        /// <example>200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_code")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// When the command was submitted.<br/>
        /// Example: 2026-09-17T08:00:00Z
        /// </summary>
        /// <example>2026-09-17T08:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("executed_at")]
        public global::System.DateTime? ExecutedAt { get; set; }

        /// <summary>
        /// Name of the process the run started, to read its logs.<br/>
        /// Example: training-job-42
        /// </summary>
        /// <example>training-job-42</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("process_name")]
        public string? ProcessName { get; set; }

        /// <summary>
        /// Why the command was not accepted. Absent when it was.<br/>
        /// Example: The sandbox did not accept the scheduled command (HTTP 404)
        /// </summary>
        /// <example>The sandbox did not accept the scheduled command (HTTP 404)</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Process timeout of the run in seconds, 0 for none.<br/>
        /// Example: 3600
        /// </summary>
        /// <example>3600</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout")]
        public int? Timeout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxScheduleExecutionV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Identifier of the run, unique in its schedule.<br/>
        /// Example: 00000000000000000042
        /// </param>
        /// <param name="scheduleId">
        /// Schedule the run belongs to.<br/>
        /// Example: schedule-0
        /// </param>
        /// <param name="sandboxName">
        /// Sandbox the command ran in.<br/>
        /// Example: baseten-api-review-0916
        /// </param>
        /// <param name="status">
        /// Whether the sandbox accepted the command. It does not report whether the command itself succeeded.<br/>
        /// Example: SUCCEEDED
        /// </param>
        /// <param name="statusCode">
        /// HTTP status the sandbox answered when the command was submitted, 0 when it could not be reached.<br/>
        /// Example: 200
        /// </param>
        /// <param name="executedAt">
        /// When the command was submitted.<br/>
        /// Example: 2026-09-17T08:00:00Z
        /// </param>
        /// <param name="processName">
        /// Name of the process the run started, to read its logs.<br/>
        /// Example: training-job-42
        /// </param>
        /// <param name="error">
        /// Why the command was not accepted. Absent when it was.<br/>
        /// Example: The sandbox did not accept the scheduled command (HTTP 404)
        /// </param>
        /// <param name="timeout">
        /// Process timeout of the run in seconds, 0 for none.<br/>
        /// Example: 3600
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxScheduleExecutionV1(
            string id,
            string scheduleId,
            string sandboxName,
            global::Baseten.SandboxScheduleExecutionStatusV1 status,
            int? statusCode,
            global::System.DateTime? executedAt,
            string? processName,
            string? error,
            int? timeout)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ScheduleId = scheduleId ?? throw new global::System.ArgumentNullException(nameof(scheduleId));
            this.SandboxName = sandboxName ?? throw new global::System.ArgumentNullException(nameof(sandboxName));
            this.Status = status;
            this.StatusCode = statusCode;
            this.ExecutedAt = executedAt;
            this.ProcessName = processName;
            this.Error = error;
            this.Timeout = timeout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxScheduleExecutionV1" /> class.
        /// </summary>
        public SandboxScheduleExecutionV1()
        {
        }

    }
}