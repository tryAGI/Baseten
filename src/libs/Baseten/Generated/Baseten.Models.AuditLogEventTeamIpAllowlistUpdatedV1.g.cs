
#nullable enable

namespace Baseten
{
    /// <summary>
    /// An administrator changed a team's inference IP allowlist.
    /// </summary>
    public sealed partial class AuditLogEventTeamIpAllowlistUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"TEAM_IP_ALLOWLIST_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TEAM_IP_ALLOWLIST_UPDATED";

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_cidrs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PreviousCidrs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_cidrs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> NewCidrs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamIpAllowlistUpdatedV1" /> class.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="teamName"></param>
        /// <param name="previousCidrs"></param>
        /// <param name="newCidrs"></param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTeamIpAllowlistUpdatedV1(
            string teamId,
            string teamName,
            global::System.Collections.Generic.IList<string> previousCidrs,
            global::System.Collections.Generic.IList<string> newCidrs,
            string eventType = "TEAM_IP_ALLOWLIST_UPDATED")
        {
            this.EventType = eventType;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.PreviousCidrs = previousCidrs ?? throw new global::System.ArgumentNullException(nameof(previousCidrs));
            this.NewCidrs = newCidrs ?? throw new global::System.ArgumentNullException(nameof(newCidrs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTeamIpAllowlistUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventTeamIpAllowlistUpdatedV1()
        {
        }

    }
}