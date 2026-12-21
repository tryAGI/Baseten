
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A user was invited to the organization.
    /// </summary>
    public sealed partial class AuditLogEventUserInvitedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"USER_INVITED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "USER_INVITED";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invited_user_email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InvitedUserEmail { get; set; }

        /// <summary>
        /// Membership role name in the organization. For a custom-role invitation this is an internal placeholder, and org_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RoleName { get; set; }

        /// <summary>
        /// Teams and team roles the invite grants when accepted. Null when the inviting path did not record teams.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("teams")]
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1>? Teams { get; set; }

        /// <summary>
        /// Roles the invitation grants in the organization. Null on rows recorded before roles were recorded, or when the inviting path did not record them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_roles")]
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1>? OrgRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventUserInvitedV1" /> class.
        /// </summary>
        /// <param name="invitedUserEmail"></param>
        /// <param name="roleName">
        /// Membership role name in the organization. For a custom-role invitation this is an internal placeholder, and org_roles carries the granted roles.
        /// </param>
        /// <param name="teams">
        /// Teams and team roles the invite grants when accepted. Null when the inviting path did not record teams.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="orgRoles">
        /// Roles the invitation grants in the organization. Null on rows recorded before roles were recorded, or when the inviting path did not record them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventUserInvitedV1(
            string invitedUserEmail,
            string roleName,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1>? teams,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1>? orgRoles,
            string eventType = "USER_INVITED")
        {
            this.EventType = eventType;
            this.InvitedUserEmail = invitedUserEmail ?? throw new global::System.ArgumentNullException(nameof(invitedUserEmail));
            this.RoleName = roleName ?? throw new global::System.ArgumentNullException(nameof(roleName));
            this.Teams = teams;
            this.OrgRoles = orgRoles;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventUserInvitedV1" /> class.
        /// </summary>
        public AuditLogEventUserInvitedV1()
        {
        }

    }
}