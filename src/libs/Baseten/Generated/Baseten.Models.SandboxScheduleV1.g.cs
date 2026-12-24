
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A command that runs in a sandbox on a schedule.<br/>
    /// Example: {"id":"schedule-0","sandbox_name":"baseten-api-review-0916","type":"CRON","value":"0 8 * * 1-5","input":{"command":"python train.py --epochs 10","name":"training-job","envs":[{"name":"API_TOKEN","value":"****","secret":true}],"working_dir":"/app","timeout":3600},"max_executions_retained":100,"created_at":"2026-09-16T22:02:11Z","updated_at":"2026-09-18T09:30:00Z","created_by":"sandbox-automation","updated_by":"sandbox-automation"}
    /// </summary>
    public sealed partial class SandboxScheduleV1
    {
        /// <summary>
        /// Identifier of the schedule, unique in its sandbox.<br/>
        /// Example: schedule-0
        /// </summary>
        /// <example>schedule-0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name of the sandbox the schedule runs in.<br/>
        /// Example: baseten-api-review-0916
        /// </summary>
        /// <example>baseten-api-review-0916</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SandboxName { get; set; }

        /// <summary>
        /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
        /// Example: CRON
        /// </summary>
        /// <example>CRON</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.SandboxScheduleTypeV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.SandboxScheduleTypeV1 Type { get; set; }

        /// <summary>
        /// When the schedule fires, in the format of type. A SLEEP schedule reads as AT with the time it resolved to.<br/>
        /// Example: 0 8 * * 1-5
        /// </summary>
        /// <example>0 8 * * 1-5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// The command a schedule runs in the sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.SandboxScheduleInputV1 Input { get; set; }

        /// <summary>
        /// How many past executions of this schedule are kept and listed. It does not limit how many times the schedule runs. Requests accept at most 1000; a schedule set otherwise can read higher.<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_executions_retained")]
        public int? MaxExecutionsRetained { get; set; }

        /// <summary>
        /// When the schedule was created.<br/>
        /// Example: 2026-09-16T22:02:11Z
        /// </summary>
        /// <example>2026-09-16T22:02:11Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// When the schedule was last created or changed.<br/>
        /// Example: 2026-09-18T09:30:00Z
        /// </summary>
        /// <example>2026-09-18T09:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Who created the schedule. Absent for schedules created before this field existed.<br/>
        /// Example: sandbox-automation
        /// </summary>
        /// <example>sandbox-automation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Who last created or changed the schedule. Absent for schedules not changed since this field existed.<br/>
        /// Example: sandbox-automation
        /// </summary>
        /// <example>sandbox-automation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_by")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxScheduleV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Identifier of the schedule, unique in its sandbox.<br/>
        /// Example: schedule-0
        /// </param>
        /// <param name="sandboxName">
        /// Name of the sandbox the schedule runs in.<br/>
        /// Example: baseten-api-review-0916
        /// </param>
        /// <param name="type">
        /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
        /// Example: CRON
        /// </param>
        /// <param name="value">
        /// When the schedule fires, in the format of type. A SLEEP schedule reads as AT with the time it resolved to.<br/>
        /// Example: 0 8 * * 1-5
        /// </param>
        /// <param name="input">
        /// The command a schedule runs in the sandbox.
        /// </param>
        /// <param name="maxExecutionsRetained">
        /// How many past executions of this schedule are kept and listed. It does not limit how many times the schedule runs. Requests accept at most 1000; a schedule set otherwise can read higher.<br/>
        /// Example: 100
        /// </param>
        /// <param name="createdAt">
        /// When the schedule was created.<br/>
        /// Example: 2026-09-16T22:02:11Z
        /// </param>
        /// <param name="updatedAt">
        /// When the schedule was last created or changed.<br/>
        /// Example: 2026-09-18T09:30:00Z
        /// </param>
        /// <param name="createdBy">
        /// Who created the schedule. Absent for schedules created before this field existed.<br/>
        /// Example: sandbox-automation
        /// </param>
        /// <param name="updatedBy">
        /// Who last created or changed the schedule. Absent for schedules not changed since this field existed.<br/>
        /// Example: sandbox-automation
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxScheduleV1(
            string id,
            string sandboxName,
            global::Baseten.SandboxScheduleTypeV1 type,
            string value,
            global::Baseten.SandboxScheduleInputV1 input,
            int? maxExecutionsRetained,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            string? createdBy,
            string? updatedBy)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.SandboxName = sandboxName ?? throw new global::System.ArgumentNullException(nameof(sandboxName));
            this.Type = type;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
            this.Input = input ?? throw new global::System.ArgumentNullException(nameof(input));
            this.MaxExecutionsRetained = maxExecutionsRetained;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.CreatedBy = createdBy;
            this.UpdatedBy = updatedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxScheduleV1" /> class.
        /// </summary>
        public SandboxScheduleV1()
        {
        }

    }
}