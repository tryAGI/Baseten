
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A pending invitation was added to a team, or its team role was changed.
    /// </summary>
    public sealed partial class AuditLogEventInvitedUserTeamRoleUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"INVITED_USER_TEAM_ROLE_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "INVITED_USER_TEAM_ROLE_UPDATED";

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
        /// Previous membership role name in the team. Null when the invitation was newly added to the team. For a custom team role this is an internal placeholder, and previous_team_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_role_name")]
        public string? PreviousRoleName { get; set; }

        /// <summary>
        /// New membership role name in the team. For a custom team role this is an internal placeholder, and new_team_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_role_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NewRoleName { get; set; }

        /// <summary>
        /// Roles the invitation granted in the team before the change. Empty when the invitation was newly added to the team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_team_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> PreviousTeamRoles { get; set; }

        /// <summary>
        /// Roles the invitation grants in the team after the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_team_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> NewTeamRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserTeamRoleUpdatedV1" /> class.
        /// </summary>
        /// <param name="invitedUserEmail"></param>
        /// <param name="teamId"></param>
        /// <param name="teamName"></param>
        /// <param name="newRoleName">
        /// New membership role name in the team. For a custom team role this is an internal placeholder, and new_team_roles carries the granted roles.
        /// </param>
        /// <param name="previousTeamRoles">
        /// Roles the invitation granted in the team before the change. Empty when the invitation was newly added to the team.
        /// </param>
        /// <param name="newTeamRoles">
        /// Roles the invitation grants in the team after the change.
        /// </param>
        /// <param name="previousRoleName">
        /// Previous membership role name in the team. Null when the invitation was newly added to the team. For a custom team role this is an internal placeholder, and previous_team_roles carries the granted roles.
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventInvitedUserTeamRoleUpdatedV1(
            string invitedUserEmail,
            string teamId,
            string teamName,
            string newRoleName,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> previousTeamRoles,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> newTeamRoles,
            string? previousRoleName,
            string eventType = "INVITED_USER_TEAM_ROLE_UPDATED")
        {
            this.EventType = eventType;
            this.InvitedUserEmail = invitedUserEmail ?? throw new global::System.ArgumentNullException(nameof(invitedUserEmail));
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.PreviousRoleName = previousRoleName;
            this.NewRoleName = newRoleName ?? throw new global::System.ArgumentNullException(nameof(newRoleName));
            this.PreviousTeamRoles = previousTeamRoles ?? throw new global::System.ArgumentNullException(nameof(previousTeamRoles));
            this.NewTeamRoles = newTeamRoles ?? throw new global::System.ArgumentNullException(nameof(newTeamRoles));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserTeamRoleUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventInvitedUserTeamRoleUpdatedV1()
        {
        }

    }
}