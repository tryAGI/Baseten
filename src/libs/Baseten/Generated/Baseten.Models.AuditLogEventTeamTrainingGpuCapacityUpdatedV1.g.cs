
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A team's limit on GPUs of one type for training jobs was set, changed or removed.
    /// </summary>
    public sealed partial class AuditLogEventTeamTrainingGpuCapacityUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"TEAM_TRAINING_GPU_CAPACITY_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TEAM_TRAINING_GPU_CAPACITY_UPDATED";

        /// <summary>
        /// ID of the team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Name of the team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// GPU type the limit applies to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gpu_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GpuType { get; set; }

        /// <summary>
        /// Most GPUs of this type the team's training jobs can use at once after the change. Null if the team no longer has a limit of its own.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_gpus")]
        public int? MaxGpus { get; set; }

        /// <summary>
        /// The limit before the change. Null if there was none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_max_gpus")]
        public int? PreviousMaxGpus { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamTrainingGpuCapacityUpdatedV1" /> class.
        /// </summary>
        /// <param name="teamId">
        /// ID of the team.
        /// </param>
        /// <param name="teamName">
        /// Name of the team.
        /// </param>
        /// <param name="gpuType">
        /// GPU type the limit applies to.
        /// </param>
        /// <param name="maxGpus">
        /// Most GPUs of this type the team's training jobs can use at once after the change. Null if the team no longer has a limit of its own.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="previousMaxGpus">
        /// The limit before the change. Null if there was none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTeamTrainingGpuCapacityUpdatedV1(
            string teamId,
            string teamName,
            string gpuType,
            int? maxGpus,
            int? previousMaxGpus,
            string eventType = "TEAM_TRAINING_GPU_CAPACITY_UPDATED")
        {
            this.EventType = eventType;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.GpuType = gpuType ?? throw new global::System.ArgumentNullException(nameof(gpuType));
            this.MaxGpus = maxGpus;
            this.PreviousMaxGpus = previousMaxGpus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamTrainingGpuCapacityUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventTeamTrainingGpuCapacityUpdatedV1()
        {
        }

    }
}