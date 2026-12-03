
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A team was updated.
    /// </summary>
    public sealed partial class AuditLogEventTeamUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"TEAM_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TEAM_UPDATED";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// The team's name after the update.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// The fields the update changed, keyed by field name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Baseten.AuditFieldChangeV1> Changes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamUpdatedV1" /> class.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="teamName">
        /// The team's name after the update.
        /// </param>
        /// <param name="changes">
        /// The fields the update changed, keyed by field name.
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTeamUpdatedV1(
            string teamId,
            string teamName,
            global::System.Collections.Generic.Dictionary<string, global::Baseten.AuditFieldChangeV1> changes,
            string eventType = "TEAM_UPDATED")
        {
            this.EventType = eventType;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.Changes = changes ?? throw new global::System.ArgumentNullException(nameof(changes));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventTeamUpdatedV1()
        {
        }

    }
}