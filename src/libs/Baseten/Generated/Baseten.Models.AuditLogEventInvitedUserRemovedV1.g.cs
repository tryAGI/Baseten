
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A pending invitation was revoked.
    /// </summary>
    public sealed partial class AuditLogEventInvitedUserRemovedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"INVITED_USER_REMOVED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "INVITED_USER_REMOVED";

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
        /// Roles the invitation granted in the organization at revocation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> OrgRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserRemovedV1" /> class.
        /// </summary>
        /// <param name="invitedUserEmail"></param>
        /// <param name="roleName">
        /// Membership role name in the organization. For a custom-role invitation this is an internal placeholder, and org_roles carries the granted roles.
        /// </param>
        /// <param name="orgRoles">
        /// Roles the invitation granted in the organization at revocation.
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventInvitedUserRemovedV1(
            string invitedUserEmail,
            string roleName,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> orgRoles,
            string eventType = "INVITED_USER_REMOVED")
        {
            this.EventType = eventType;
            this.InvitedUserEmail = invitedUserEmail ?? throw new global::System.ArgumentNullException(nameof(invitedUserEmail));
            this.RoleName = roleName ?? throw new global::System.ArgumentNullException(nameof(roleName));
            this.OrgRoles = orgRoles ?? throw new global::System.ArgumentNullException(nameof(orgRoles));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserRemovedV1" /> class.
        /// </summary>
        public AuditLogEventInvitedUserRemovedV1()
        {
        }

    }
}