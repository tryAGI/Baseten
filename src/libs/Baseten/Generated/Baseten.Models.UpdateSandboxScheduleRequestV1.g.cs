
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Fields to change. Omitted fields remain unchanged.<br/>
    /// Example: {"value":"0 9 * * 1-5"}
    /// </summary>
    public sealed partial class UpdateSandboxScheduleRequestV1
    {
        /// <summary>
        /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
        /// Example: CRON
        /// </summary>
        /// <example>CRON</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.SandboxScheduleTypeV1JsonConverter))]
        public global::Baseten.SandboxScheduleTypeV1? Type { get; set; }

        /// <summary>
        /// When the schedule fires, in the format of type.<br/>
        /// Example: 0 9 * * 1-5
        /// </summary>
        /// <example>0 9 * * 1-5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// The command a schedule runs in the sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public global::Baseten.SandboxScheduleInputV1? Input { get; set; }

        /// <summary>
        /// How many past executions of this schedule are kept and listed. Once reached, recording a new run deletes the oldest. It does not limit how many times the schedule runs. Defaults to 100, which suits most schedules; raise it only to keep a longer history, up to the limit of 1000. Lowering it deletes the oldest runs beyond the new value.<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_executions_retained")]
        public int? MaxExecutionsRetained { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSandboxScheduleRequestV1" /> class.
        /// </summary>
        /// <param name="type">
        /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
        /// Example: CRON
        /// </param>
        /// <param name="value">
        /// When the schedule fires, in the format of type.<br/>
        /// Example: 0 9 * * 1-5
        /// </param>
        /// <param name="input">
        /// The command a schedule runs in the sandbox.
        /// </param>
        /// <param name="maxExecutionsRetained">
        /// How many past executions of this schedule are kept and listed. Once reached, recording a new run deletes the oldest. It does not limit how many times the schedule runs. Defaults to 100, which suits most schedules; raise it only to keep a longer history, up to the limit of 1000. Lowering it deletes the oldest runs beyond the new value.<br/>
        /// Example: 100
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateSandboxScheduleRequestV1(
            global::Baseten.SandboxScheduleTypeV1? type,
            string? value,
            global::Baseten.SandboxScheduleInputV1? input,
            int? maxExecutionsRetained)
        {
            this.Type = type;
            this.Value = value;
            this.Input = input;
            this.MaxExecutionsRetained = maxExecutionsRetained;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSandboxScheduleRequestV1" /> class.
        /// </summary>
        public UpdateSandboxScheduleRequestV1()
        {
        }

    }
}