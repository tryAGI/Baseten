
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A pending invitation was removed from a team.
    /// </summary>
    public sealed partial class AuditLogEventInvitedUserRemovedFromTeamV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"INVITED_USER_REMOVED_FROM_TEAM"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "INVITED_USER_REMOVED_FROM_TEAM";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invited_user_email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InvitedUserEmail { get; set; }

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
        /// Membership role name the invitation held in the team, or null if none was set. For a custom team role this is an internal placeholder, and team_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_name")]
        public string? RoleName { get; set; }

        /// <summary>
        /// Roles the invitation held in the team at removal.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> TeamRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserRemovedFromTeamV1" /> class.
        /// </summary>
        /// <param name="invitedUserEmail"></param>
        /// <param name="teamId"></param>
        /// <param name="teamName"></param>
        /// <param name="teamRoles">
        /// Roles the invitation held in the team at removal.
        /// </param>
        /// <param name="roleName">
        /// Membership role name the invitation held in the team, or null if none was set. For a custom team role this is an internal placeholder, and team_roles carries the granted roles.
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventInvitedUserRemovedFromTeamV1(
            string invitedUserEmail,
            string teamId,
            string teamName,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> teamRoles,
            string? roleName,
            string eventType = "INVITED_USER_REMOVED_FROM_TEAM")
        {
            this.EventType = eventType;
            this.InvitedUserEmail = invitedUserEmail ?? throw new global::System.ArgumentNullException(nameof(invitedUserEmail));
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.RoleName = roleName;
            this.TeamRoles = teamRoles ?? throw new global::System.ArgumentNullException(nameof(teamRoles));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserRemovedFromTeamV1" /> class.
        /// </summary>
        public AuditLogEventInvitedUserRemovedFromTeamV1()
        {
        }

    }
}