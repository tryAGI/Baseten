
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A team was created.
    /// </summary>
    public sealed partial class AuditLogEventTeamCreatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"TEAM_CREATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TEAM_CREATED";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamCreatedV1" /> class.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="teamName"></param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTeamCreatedV1(
            string teamId,
            string teamName,
            string eventType = "TEAM_CREATED")
        {
            this.EventType = eventType;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamCreatedV1" /> class.
        /// </summary>
        public AuditLogEventTeamCreatedV1()
        {
        }

    }
}