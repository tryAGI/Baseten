
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A team and team role an invitation grants when accepted. Not itself an event<br/>
    /// payload.
    /// </summary>
    public sealed partial class AuditLogEventInvitedUserTeamAssignmentV1
    {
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
        /// Membership role name in the team, or null if none was set. For a custom team role this is an internal placeholder, and team_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_role_name")]
        public string? TeamRoleName { get; set; }

        /// <summary>
        /// Roles the invitation grants in the team. Null on rows recorded before roles were recorded.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_roles")]
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1>? TeamRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserTeamAssignmentV1" /> class.
        /// </summary>
        /// <param name="teamId">
        /// ID of the team.
        /// </param>
        /// <param name="teamName">
        /// Name of the team.
        /// </param>
        /// <param name="teamRoleName">
        /// Membership role name in the team, or null if none was set. For a custom team role this is an internal placeholder, and team_roles carries the granted roles.
        /// </param>
        /// <param name="teamRoles">
        /// Roles the invitation grants in the team. Null on rows recorded before roles were recorded.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventInvitedUserTeamAssignmentV1(
            string teamId,
            string teamName,
            string? teamRoleName,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1>? teamRoles)
        {
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.TeamRoleName = teamRoleName;
            this.TeamRoles = teamRoles;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserTeamAssignmentV1" /> class.
        /// </summary>
        public AuditLogEventInvitedUserTeamAssignmentV1()
        {
        }

    }
}